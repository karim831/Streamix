---
name: app-configuration
description: Documents how configuration works in the Streamix API — appsettings.json safe defaults, Docker env vars, the IDE-only Development.json, Cors:ServerDomain/Origins as the single source for RP ID/cookie domain/CORS, and the array index-merge pitfall. Use when adding or changing any setting, connection string, or deployment value.
---

# Application configuration

## The three layers (and only these)

1. **`Src/Presentation/appsettings.json`** — safe shared defaults only. No secrets, no
   per-deployment values. The file's own comment says: *"Settings missing in
   appsetting.json exists in api compose file as env var"*. Every options section appears
   here with non-secret defaults (`Jwt.Algorithm`, `Otp.*`, `Cookies.*`, `Session.*`,
   `Smtp.EmailSender`, `Cors.PreflightMaxAgeMinutes`, `Cors:Origins` entries **without**
   `Origin`/`ServerDomain`).
2. **Deployment env vars** — all deployment-specific and secret values arrive as environment
   variables through Docker Compose in `../deployment/` (sibling of this repo):
   - `deployment/compose.yaml` `include:`s `api/compose.yaml`, the infrastructure services,
     and `traefik/compose.yaml`, each with its own `env_file` from `deployment/envs/`.
   - `deployment/api/compose.yaml` maps them to .NET config via double-underscore env vars:
     `CONNECTIONSTRINGS__PGSQL`, `CONNECTIONSTRINGS__REDIS`, `CONNECTIONSTRINGS__RABBITMQ`,
     `SMTP__HOST`, `SMTP__PORT`, `SMTP__USERNAME`, `SMTP__PASSWORD`, `JWT__KEY`,
     `JWT__VALIDISSUER`, `JWT__VALIDAUDIENCE`, `CORS__SERVERDOMAIN`,
     `CORS__ORIGINS__0__ORIGIN`, `ALLOWEDHOSTS`, plus `ASPNETCORE_ENVIRONMENT` and ports.
   - Values like `JWT_KEY`, `POSTGRES_PASSWORD`, `REDIS_PASSWORD`, `DOMAIN`, `URL_SCHEME`,
     `HTTP_PORT` live in `deployment/.env` and `deployment/envs/*.env` — **reference them by
     name only; never copy values into code, docs, or skills**.
   - Note: `ASPNETCORE_ENVIRONMENT` is `Development` inside the container, so
     `appsettings.Development.json` IS loaded in Docker — but compose env vars override it.
3. **`Src/Presentation/appsettings.Development.json`** — a full local copy of every value
   Docker supplies (connection strings to localhost, keys, SMTP to Mailpit, `Cors:ServerDomain`
   = `streamix.localhost`, concrete `Cors:Origins` entries). Its header comment says it is for
   local debugging only and contains local throwaway credentials. **User secrets are not used.**
   There is **no `appsettings.Production.json`** — do not create one.

## `Cors:ServerDomain` / `Cors:Origins` is the single source of truth

Three consumers derive from the `Cors` section — never duplicate these values elsewhere:

- **Passkey RP ID + origin validation**: `IdentityConfigurator.ConfigurePasskeys` binds
  `IdentityPasskeyOptions.ServerDomain = cors.ServerDomain` and sets
  `ValidateOrigin = !context.CrossOrigin && cors.Origins.Any(o => o.AllowPasskeys &&
  o.Origin == context.Origin)` (`Src/Infrastructure/Identity/IdentityConfigurator.cs`).
- **Cookie domain**: `SessionCookieManager` and `PasskeyCookieConfigurator` set
  `Cookie.Domain = cors.Value.ServerDomain`.
- **CORS policy**: `AppCorsPolicyProvider` matches the request `Origin` header against
  `Cors:Origins` rules at runtime (`Src/Infrastructure/Cors/`).

So the browser origin must appear in `Cors:Origins` with `AllowPasskeys: true` for passkey
ceremonies to work, and `ServerDomain` must be the parent domain shared by `app.` and `api.`.

## The array index-merge pitfall

`Cors:Origins` is a JSON array bound across configuration layers **by index**. Fields of the
same entry must be defined together in ONE layer. In `appsettings.json` the origin entry
defines `Methods`/`Headers`/`AllowCredentials`/`AllowPasskeys` but NOT `Origin`/`ServerDomain`;
`appsettings.Development.json` and the compose env var `CORS__ORIGINS__0__ORIGIN` supply the
origin value. If you add `Cors:Origins:1` in one layer but only index `0` elsewhere, indexes
shift and rules silently bind to the wrong entries. When adding a second origin, add the full
element (all fields) in every layer that needs it, or extend `CORS__ORIGINS__N__*` env vars
in `deployment/api/compose.yaml`.

## Adding a new setting — checklist

1. Add the property to the options class with `SectionName` const and DataAnnotations where
   possible (see `options-and-configurators` skill).
2. Put safe defaults in `appsettings.json`; put the IDE-local full value in
   `appsettings.Development.json` (including localhost connection strings if relevant).
3. If the value differs per deployment or is a secret, add the `SECTION__KEY` env var in
   `deployment/api/compose.yaml` `environment:` referencing a variable from
   `deployment/.env` or `deployment/envs/*.env`. For arrays use `__0__`, `__1__` index syntax.
4. Never put secrets in `appsettings.json` or `appsettings.Development.json` beyond the
   existing throwaway local credentials pattern — and never commit real secrets anywhere.
5. `ValidateOnStart()` means a missing required value crashes startup — check the exception
   message names the config path.
