---
name: local-dev-and-docker
description: Explains how to run the Streamix API locally and in Docker — the compose stack layout, env files, Traefik hostnames (api.streamix.localhost), IDE debugging via appsettings.Development.json, the health endpoint, and common failure causes. Use when starting the stack, debugging startup/config failures, or working with deployment files.
---

# Local dev and Docker

## Layout

The API repo is `Api/`; deployment is a **sibling directory** `../deployment/` (not inside
the repo). `deployment/compose.yaml` is the entry point — it uses Compose `include:` to pull
in:

- `api/compose.yaml` — the `streamix.api` service (builds `Api/Dockerfile`, context `../../Api`)
- `infrastructure/persistence/database/compose.yaml` — Postgres (`streamix-postgres`)
- `infrastructure/persistence/redis/compose.yaml` — Redis (`streamix-redis`)
- `infrastructure/messaging/compose.yaml` — RabbitMQ (`streamix-rabbitmq`)
- `infrastructure/email/compose.yaml` — Mailpit (`streamix-mailpit`, SMTP + web UI)
- `traefik/compose.yaml` — Traefik v3 reverse proxy (`streamix-traefik`, port 80, Docker
  provider, dynamic config from container labels, dashboard at `traefik.${DOMAIN}` behind
  basicauth)

Two docker networks: `streamix-traefik` (proxy ↔ api) and `streamix-backend` (api ↔ infra).

## Env files (names only — never copy values)

- `deployment/.env` — secrets shared by interpolation: `POSTGRES_USER`, `POSTGRES_PASSWORD`,
  `REDIS_PASSWORD`, `RABBITMQ_USER`, `RABBITMQ_PASSWORD`, `MP_SMTP_*` (Mailpit), `JWT_KEY`,
  `HMACSHA256_KEY`, `TRAEFIK_DASHBOARD_USERS`.
- `deployment/envs/*.env` — per-service non-secret values: `api.env` (`HTTP_PORT`), 
  `domain.env` (`DOMAIN`, `URL_SCHEME`), `postgres.env`, `redis.env`, `rabbitmq.env`,
  `smtp.env` (host/port only). Each included compose file lists the env files it needs.
- `DOMAIN=streamix.localhost`, `URL_SCHEME=http` in the checked-in envs — hostnames are
  `api.streamix.localhost`, `app.streamix.localhost`, `traefik.streamix.localhost`.
  `*.localhost` resolves to 127.0.0.1 on most systems; if not, add it to `/etc/hosts`.

## Running the whole stack

```
cd ../deployment
docker compose up -d --build        # builds Api/Dockerfile and starts everything
```

API container: `ASPNETCORE_ENVIRONMENT=Development`, port `${HTTP_PORT}` (5000), healthcheck
`curl -f http://localhost:${HTTP_PORT}/health`. Traefik routes `Host(`api.${DOMAIN}`)` to it;
Swagger/OpenAPI is mapped **only in Development** (`Program.cs`) — but note Development env
means it IS exposed in this compose setup at `/swagger`.

API endpoints are versioned: `/api/v1/...` (`DefaultMapper`), auth under `/api/v1/auth/...`.
Health: `GET /health` (NpgSql + Redis checks, JSON report written inline in `Program.cs`).

## Running from the IDE (Rider/dotnet)

```
dotnet run --project Src/Presentation   # or F5/Rider run config on Presentation.csproj
```

`appsettings.Development.json` supplies every value locally: connection strings point at
`localhost` ports matching the compose-published infra ports, `Cors:ServerDomain` =
`streamix.localhost` with origins `http://app.streamix.localhost` and
`http://app.streamix.localhost:4200` (Angular dev server). So: start the compose stack for
infra first (or all of it), then run the API from the IDE. `MigrateDatabaseAsync()` runs on
startup in Development, applying EF migrations automatically.

Build: `dotnet build Api.slnx` (solution is `.slnx`, .NET 10 SDK). There are **no test
projects** — verification is build + manual endpoint checks.

## Common failure causes

- **Startup crash naming a config path** → a `ValidateOnStart()` options check failed
  (`JwtOptionsValidator`, `AppCorsOptionsValidator`, `SessionOptionsValidator`,
  `IdentityPasskeyOptionsValidator`, `BaseCookieOptionsValidator`). Missing env var in
  compose, or `appsettings.Development.json` value removed.
- **CORS errors in browser** → request `Origin` not in `Cors:Origins`, or entry missing
  `AllowCredentials`/`AllowPasskeys`; remember origins merge by index across config layers.
- **Passkey "origin" errors** → RP ID is `Cors:ServerDomain`, origin must exactly match a
  configured `Cors:Origins` entry with `AllowPasskeys: true` (see `auth-and-passkeys`).
- **Login works but API calls 401** → session cookie `Domain` is `Cors:ServerDomain`; calling
  `localhost:5000` directly instead of `api.streamix.localhost` won't send the cookie.
- **OTP email never arrives** → check Mailpit UI (port 8025) and `Smtp__*` env vars;
  `TransientEmailException` is retried 3× then faulted/discarded by
  `SendOtpByEmailDefinition`.
- **`docker compose build` fails on `Src/Domain/Domain.csproj`** → known issue: `Dockerfile`
  still copies the old `Domain` project path; the project was renamed to `Core`
  (rename is uncommitted in the working tree). Fix the COPY line when the rename lands.
- **RabbitMQ/Redis/Postgres connection errors** → infra containers unhealthy; check
  `docker compose ps` and that the matching `envs/*.env` files were picked up by `include:`.
