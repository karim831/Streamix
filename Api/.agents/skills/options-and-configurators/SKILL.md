---
name: options-and-configurators
description: Shows how to register services and options in the Streamix API via the IConfigurator convention — adding a configurator class, an options record with SectionName, DataAnnotations and IValidateOptions, ValidateOnStart, and cross-option Configure dependencies. Use when wiring a new service, adding a settings section, or changing how options bind.
---

# Configurators and options

## The IConfigurator convention

`IConfigurator` (`Application/Shared/Contracts/Configurators/IConfigurator.cs`) has one method:
`void Configure(IServiceCollection services, IConfiguration configuration)`.

`DependencyInjection.ApplyConfiguratorsFromAssemblies` (`Src/Presentation/DependencyInjection.cs`)
reflects over the `Presentation`, `Infrastructure`, and `Application` assemblies, instantiates
every non-abstract `IConfigurator` (parameterless), and calls `Configure`. **Creating the class
IS the registration** — there is no list to update.

Rules observed:

- Configurators are `internal sealed class` with no explicit constructor (or primary ctor).
- One configurator per concern/folder: `JwtConfigurator`, `CorsConfigurator`,
  `ContextConfigurator`, `MessagingConfigurator`, etc. Name it `<Concern>Configurator` and put
  it beside the code it wires.
- Ordering between configurators is **not guaranteed** (reflection order). Never depend on
  another configurator having run — use `IOptions<T>` / `IValidateOptions<T>` cross-dependencies
  inside `Configure<>` callbacks instead (see below).

## Adding an options class + validation

Canonical example: `Infrastructure/Authentication/Jwts/`.

1. **Options record** — `public sealed record XxxOptions` with
   `public const string SectionName = "Xxx";` and DataAnnotations on properties:
   ```csharp
   public sealed record JwtOptions
   {
       public const string SectionName = "Jwt";
       [Range(1, 1440)] public int LifeTimeInMinutes { get; init; }
       [Required, MinLength(1)] public required string ValidIssuer { get; init; }
       // ...
   }
   ```
2. **Configurator** — in the same feature folder:
   ```csharp
   internal sealed class XxxConfigurator : IConfigurator
   {
       public void Configure(IServiceCollection services, IConfiguration configuration)
       {
           services.AddOptions<XxxOptions>()
               .BindConfiguration(XxxOptions.SectionName)
               .ValidateDataAnnotations()
               .ValidateOnStart();

           services.AddSingleton<IValidateOptions<XxxOptions>, XxxOptionsValidator>();
           // ... service registrations
       }
   }
   ```
   Variants seen: `Bind(configuration.GetSection(SectionName))` (`CorsConfigurator`) and
   chained `.BindConfiguration(defaults).BindConfiguration(specific)` for layered options
   (`CookieExtensions.AddCookieOptions`).
3. **Custom validator** — `internal sealed class XxxOptionsValidator : IValidateOptions<XxxOptions>`
   returning `ValidateOptionsResult.Success`/`Fail(...)` for rules DataAnnotations can't express
   (e.g. `JwtOptionsValidator` checks Base64 key length per algorithm; `SessionOptionsValidator`
   checks `RememberMeDays >= DefaultDays`).

`ValidateOnStart()` means invalid/missing config throws at host startup — this is the intended
fail-fast behavior; don't remove it.

## Cross-option dependencies

When one options class derives from another, configure it inside the consumer's configurator
with `IOptions<T>` injection, not by reading `IConfiguration`:

```csharp
// IdentityConfigurator.ConfigurePasskeys
services.AddOptions<IdentityPasskeyOptions>()
    .Configure<IOptions<AppCorsOptions>>((ops, corsAccessor) =>
    {
        ops.ServerDomain = corsAccessor.Value.ServerDomain;
        ops.ValidateOrigin = ...;
    })
    .ValidateOnStart();
services.TryAddSingleton<IValidateOptions<IdentityPasskeyOptions>, IdentityPasskeyOptionsValidator>();
```

`PasskeyCookieConfigurator` does the same to copy `IdentityPasskeyOptions.AuthenticatorTimeout`
into cookie `ExpireTimeSpan`.

## Cookie options variant

Cookies use `services.AddCookieOptions<TOptions>(SectionName)` (`Shared/Cookies/CookieExtensions.cs`),
which binds `Cookies:Defaults` first, then the specific section (e.g. `Cookies:SessionToken`),
validates DataAnnotations + `BaseCookieOptionsValidator<T>` (SameSite=None requires Secure;
Secure required in Production), and registers `IValidateOptions`. Options classes derive from
`BaseCookieOptions`. See `SessionTokenCookieOptions` / `PasskeyCookieOptions`.

## Service registration styles used

- `services.AddScoped<IFoo, Foo>()` / `TryAddScoped` — most managers/stores.
- `services.AddSingleton<IFoo, Foo>()` — stateless services (`JwtTokenGenerator`, `SmtpClientService`).
- Scrutor `services.Scan(...)` for open generics (`IEmailSender<>` in `EmailConfigurator`).
- Scrutor handler scan is already done by `HandlerConfigurator` — don't re-register handlers.
