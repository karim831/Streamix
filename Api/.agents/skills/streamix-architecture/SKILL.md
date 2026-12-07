---
name: streamix-architecture
description: Explains the Streamix API layered architecture and where code belongs. Use when adding any new type, deciding which project or folder a file goes in, checking what a layer may reference, or before creating handlers, endpoints, entities, stores, or configurators.
---

# Streamix API architecture

Solution: `Api.slnx` with four projects under `Src/`. Dependency direction is strictly one-way:

```
Presentation → Infrastructure → Application → Core
```

- `Core` — domain primitives only: entities (`Core/Entities/Identity/User.cs`, `Session.cs`, `Otp.cs`), `Entity`/`IEntity`, the `Result`/`Error` types (`Core/Results/`), and data-annotation attributes (`Core/DataAnnotations/`). No ASP.NET or EF usage beyond the Identity base classes it inherits.
- `Application` — use-case layer: commands + handlers (`Handlers/Auth/...`), messaging contracts and consumers (`Messaging/`), ports as interfaces (`Shared/Contracts/`), decorators (`Shared/Decorators/`), and the `IConfigurator` implementations that wire the layer (`Shared/Configurators/`). Depends only on `Core`.
- `Infrastructure` — all implementations: EF Core (`Persistence/PgSql/`), Redis (`Persistence/Redis/`), transactions (`Persistence/Transactions/`), Identity/JWT/OTP/session/passkey managers (`Authentication/`), email (`Emails/`), CORS (`Cors/`), crypto (`Cryptography/`), messaging (`Messaging/`). Depends on `Application`.
- `Presentation` — the host: minimal API endpoint mappers (`Modules/`), cookie options/managers (`Shared/Cookies/`), JWT bearer schemes (`Shared/Authentication/`), problem-details pipeline (`Shared/Results/`), OpenAPI (`Shared/OpenApi/`), and `Program.cs` + `DependencyInjection.cs`. Depends on `Infrastructure` only (never on `Application` or `Core` directly — go through contracts).

## "I need to add X" map

| I need to add… | Put it in |
|---|---|
| A command or its handler | `Src/Application/Handlers/<Area>/<Feature>/<Name>/` — see `add-feature-slice` skill |
| A handler validator | Same folder as the command, `public class <Command>Validator : AbstractValidator<<Command>>` |
| A request/response DTO for an endpoint | `Src/Presentation/Modules/<Module>/Endpoints/<Feature>/` next to the mapper |
| An endpoint | `Src/Presentation/Modules/<Module>/Endpoints/.../*EndpointMapper.cs` implementing `IEndpointMapper<TGroup>` |
| A route group | `Src/Presentation/Modules/<Module>/` implementing `IEndpointGroupMapper<TParent>` |
| A port interface consumed by handlers | `Src/Application/Shared/Contracts/<Area>/` |
| Its implementation | `Src/Infrastructure/<Area>/` |
| An entity | `Src/Core/Entities/` (Identity entities under `Entities/Identity/`) |
| An EF entity configuration | `Src/Infrastructure/Persistence/PgSql/EntityConfigurations/` |
| A custom store | `Src/Infrastructure/Persistence/<Provider>/Stores/` |
| A message + consumer | Contract in `Src/Application/Messaging/`, consumer definition in `Src/Infrastructure/Messaging/` |
| An options class + validator | Beside its configurator in `Src/Infrastructure/.../Options/` (or `Src/Presentation/Shared/Cookies/...` for cookies) |
| DI registration | A new `IConfigurator` class — never edit a central list (see `options-and-configurators` skill) |
| A decorator for handlers | `Src/Application/Shared/Decorators/` + a `HandlerDecoration<T>` class |
| A shared error | `Src/Application/Handlers/<Area>/Shared/Describers/` as an `Error` record, or extend `Core/Results/Errors/Error.cs` |

## Naming and style conventions (observed everywhere)

- File-scoped namespaces matching the folder path (`namespace Application.Handlers.Auth.Passkeys.RegisterPasskey;`).
- Handlers, configurators, stores, managers: `internal sealed class` with **primary constructors** (`internal sealed class RegisterPasskeyCommandHandler(UserManager<User> userManager, ...) : ICommandHandler<...>`).
- Commands/requests/responses/options: `public sealed record`, positional parameters.
- Options classes expose `public const string SectionName = "..."`.
- Static helpers are `public static class`; extension members use the new `extension(Type)` syntax in a few places (`DependencyInjection.cs`, `IdentityPasskeyOptionsExtensions.cs`, `AuthenticationErrorDescriberExtensions.cs`) — both classic `this` extensions and `extension` members exist; prefer matching the file you're editing.
- Table names are pluralized with Humanizer (`nameof(Session).Pluralize()` in `SessionConfiguration.cs`, `AppDbContext.cs`).
- Logging uses `[LoggerMessage]` source-generated partials (`PasskeyServiceLog.cs`), not string interpolation.

## Dependency rules — never violate

- `Core` must not reference ASP.NET Core, EF Core, or any Infrastructure/Application type.
- `Application` must not reference EF Core, Npgsql, Redis, MailKit, or `Microsoft.AspNetCore.Http`. It *does* use `Microsoft.AspNetCore.Identity` types (`UserManager<User>`) — that package flows transitively via `Core` → `Microsoft.AspNetCore.Identity.EntityFrameworkCore`. New Application code should depend on ports (`IUserContext`, `IPasskeyManager`, …) rather than adding new framework dependencies.
- `Presentation` must not reference `Application` or `Core` project types directly for business logic — it talks to handlers through `Application.Shared.Contracts` (which it reaches transitively via `Infrastructure`).
- Handlers return `Core.Results.Result`/`Result<T>`; they never throw for expected failures and never return `IActionResult`.

## Registration is convention-based — do not hand-wire

- Every non-abstract `IConfigurator` in `Presentation`, `Infrastructure`, and `Application` assemblies is discovered and run by `DependencyInjection.ApplyConfiguratorsFromAssemblies` (`Src/Presentation/DependencyInjection.cs`). Adding a configurator class is the entire registration step.
- `ICommandHandler<>`/`ICommandHandler<,>` implementations are Scrutor-scanned from the Application assembly (`HandlerConfigurator.cs`) — scoped lifetime, no manual `AddScoped`.
- `IValidator<T>` implementations are scanned by `ValidationConfigurator.cs` (`AddValidatorsFromAssemblies(..., includeInternalTypes: true)`).
- `IEndpointMapper<>`/`IEndpointGroupMapper` are discovered by reflection in `EndpointMappingExtensions.MapEndpoints`.
- MassTransit consumers are scanned from `Infrastructure` + `Application` assemblies (`MessagingConfigurator.cs`).
