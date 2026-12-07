---
name: add-feature-slice
description: Step-by-step procedure for adding a command end to end in the Streamix API — command record, handler, validator, request DTO, endpoint mapper, and route group — using the existing passkey/OTP slices as templates. Use when adding any new API endpoint or use case.
---

# Add a feature slice

Everything is auto-discovered. You create files; you never edit a registration list.

## Template slice (copy this shape)

Use `Src/Application/Handlers/Auth/Passkeys/RegisterPasskey/` +
`Src/Presentation/Modules/Auth/Endpoints/Passkeys/RegisterPasskey/` as the canonical example.

## Step 1 — Command (Application)

Create `Src/Application/Handlers/<Area>/<Feature>/<CommandName>/` with:

- `<CommandName>Command.cs` — `public sealed record <CommandName>Command(...) : Command;`
  (`Command` is the marker base record in `Application/Shared/Contracts/Handlers/Command.cs`).
  Parameterless commands expose a singleton: `public static readonly <CommandName>Command Instance = new();`
  (see `CreatePasskeyOptionsCommand.cs`).
- `<CommandName>CommandHandler.cs` — `internal sealed class` with a primary constructor,
  implementing `ICommandHandler<<CommandName>Command>` (returns `Task<Result>`) or
  `ICommandHandler<<CommandName>Command, TResponse>` (returns `Task<Result<TResponse>>`).
- `<CommandName>CommandValidator.cs` (only if input needs rules) —
  `public class <CommandName>CommandValidator : AbstractValidator<<CommandName>Command>`.
  It is picked up automatically; the global `ValidationDecorator` turns failures into a
  `ValidationProblemError` (HTTP 400) before your handler runs.

Handler rules observed in the codebase:

- Return `Result.Success()`, `Result<T>.Success(value)`, or an `Error` (implicit conversion).
  Define expected errors as static properties on a describer
  (e.g. `AuthenticationErrorDescriber` in `Handlers/Auth/Shared/Describers/`).
- Call `await unitOfWork.SaveChangesAsync(ct)` after mutating stores — `AppUserStore` has
  `AutoSaveChanges = false`, so nothing persists otherwise.
- Resolve the current user via `IUserContext.UserId` + `UserManager<User>.FindByIdAsync`
  for authenticated endpoints (see `RegisterPasskeyCommandHandler.cs`).
- Pass `ct` through to store/manager calls.

## Step 2 — Request DTO + endpoint (Presentation)

Create `Src/Presentation/Modules/<Module>/Endpoints/<Feature>/` with:

- `<Name>Request.cs` — `public sealed record` mirroring the command fields, plus an implicit
  conversion to the command:
  ```csharp
  public static implicit operator <CommandName>Command(<Name>Request request) =>
      new <CommandName>Command(request.Foo, request.Bar);
  ```
  For raw JSON payloads (e.g. passkey credentials) bind `System.Text.Json.JsonElement` and
  call `.GetRawText()` in the conversion (`RegisterPasskeyRequest.cs`).
- `<Name>EndpointMapper.cs` — `internal sealed class ... : IEndpointMapper<TGroupMapper>`:
  ```csharp
  public void MapEndpoint(IEndpointRouteBuilder parent)
  {
      parent.MapPost("/route", Endpoint)
          .RequireAuthorization()          // omit for anonymous endpoints
          .Produces<TResponse>(StatusCodes.Status201Created)
          .Produces<ApiErrorResult>(StatusCodes.Status400BadRequest)
          .Produces<ApiErrorResult>(StatusCodes.Status401Unauthorized);
  }
  ```
  The `Endpoint` method injects `ICommandHandler<<Command>Command[, TResponse]>` (or the
  `, TResponse` variant), the request record, and any needed services, then maps the result:
  ```csharp
  var result = await handler.HandleAsync(request, ct);
  return result.Match(
      value => TypedResults.Created((string?)null, value),   // or Content/Ok
      error => error.ToProblem());
  ```
  See `LoginEndpointMapper.cs` for the variant that also writes a cookie on success.

## Step 3 — Route group (only if a new module/area)

Groups are classes implementing `IEndpointGroupMapper<TParent>`; the generic argument is the
parent group type. Root groups implement plain `IEndpointGroupMapper`.

- Root: `DefaultMapper` → `/api/v{version:apiVersion}` (`Shared/Endpoints/DefaultMapper.cs`).
- Existing child: `AuthEndpointGroupMapper : IEndpointGroupMapper<DefaultMapper>` → `/auth` +
  `WithTags("Auth")` (`Modules/Auth/AuthEndpointGroupMapper.cs`).

To add endpoints under `/auth`, just set `IEndpointMapper<AuthEndpointGroupMapper>` — no new
group needed. A mapper may have only ONE parent; `EndpointMappingExtensions` throws otherwise.

## Step 4 — Shared response/error types (only if needed)

- Response records shared across handlers go in `Handlers/<Area>/Shared/Responses/`
  (e.g. `AuthenticatedResponse.cs`). Mark fields that must not serialize with
  `[property: JsonIgnore]` (session tokens).
- New error kinds: add an `Error` subclass in `Core/Results/Errors/Error.cs` or reuse
  `NotFoundError`/`ConflictError`/`ValidationError`/`AuthenticationError`. `ToProblem()` maps
  `ErrorType` → status automatically (`ResultExtensions.cs`).

## Checklist after adding the slice

- [ ] Command is `public sealed record ... : Command`; handler is `internal sealed` with primary ctor.
- [ ] Validator named `<Command>Validator`, public, in the same folder.
- [ ] Endpoint mapper is `internal sealed`, implements `IEndpointMapper<TGroup>` with exactly one parent group.
- [ ] `Produces<>`/`Produces<ApiErrorResult>` cover every status the endpoint can return.
- [ ] `RequireAuthorization()` present unless the endpoint is intentionally anonymous.
- [ ] Handler calls `unitOfWork.SaveChangesAsync(ct)` when it writes to EF.
- [ ] `dotnet build Api.slnx` succeeds; hit the endpoint via Swagger at `/swagger` in Development.
