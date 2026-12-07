# Streamix API — agent notes

ASP.NET Core 10 minimal API (.NET 10, C# latest) with a four-project layered solution:
`Core` ← `Application` ← `Infrastructure` ← `Presentation` (see `Src/`).

## Agent skills

Project conventions live in `.agents/skills/` — invoke the matching skill before working in an area:

| Skill | Use when |
|---|---|
| `streamix-architecture` | Deciding which project/folder a new type belongs in; checking layer dependency rules |
| `add-feature-slice` | Adding any command/query endpoint end to end |
| `app-configuration` | Adding or changing settings, connection strings, or deployment values |
| `options-and-configurators` | Registering services/options via the `IConfigurator` convention |
| `persistence-and-messaging` | EF Core entities/migrations, Redis stores, MassTransit consumers/outbox |
| `auth-and-passkeys` | Login, sessions, JWT, cookies, passkeys, CORS origins |
| `local-dev-and-docker` | Running the stack, compose/env files, Traefik hostnames, startup failures |

## Build & run

- Build: `dotnet build Api.slnx` (or `Src/Presentation/Presentation.csproj`)
- Run API from IDE/CLI: `dotnet run --project Src/Presentation` — `appsettings.Development.json` supplies all local values; infra must be running (see `local-dev-and-docker` skill; compose stack lives in `../deployment/`)
- Docker: `cd ../deployment && docker compose up -d --build`
- API base path: `/api/v1`; auth endpoints under `/api/v1/auth`; health at `/health`; Swagger at `/swagger` in Development
- Unit tests live in `Tests/Streamix.Tests` (xunit) — run `dotnet test`; internals are visible via `InternalsVisibleTo`

## Conventions at a glance

- Handlers/commands return `Core.Results.Result`; expected failures are `Error` records, never exceptions
- Everything is auto-discovered: `IConfigurator` (DI), `ICommandHandler<>` (Scrutor), `IValidator<>` (FluentValidation), `IEndpointMapper<>`/`IEndpointGroupMapper` (reflection), MassTransit consumers — no manual registration lists
- Handlers must call `IUnitOfWork.SaveChangesAsync(ct)` to persist (`AutoSaveChanges = false`)
- Never put secrets in `appsettings.json`; deployment values come from `../deployment` env vars; `Cors:ServerDomain`/`Cors:Origins` is the single source for RP ID, cookie domain, and CORS
