---
name: auth-and-passkeys
description: Explains authentication in the Streamix API — email OTP login/register, session cookie + JWT issuance, passkey registration via ASP.NET Core Identity, the app./api. subdomain layout, and cross-origin pitfalls (origin vs RP ID, cookie domain, ExpireTimeSpan). Use when touching login, sessions, tokens, cookies, passkeys, CORS, or auth errors.
---

# Auth and passkeys

## The two credential flows

**Passwordless email OTP** (`Handlers/Auth/PasswordlessOtp/`):

1. `POST /auth/otp/email` (`CreateEmailOtpCommand`) → `OtpManager.CreateAsync` generates a
   numeric code (`OtpOptions.Size`), stores only its HMAC-SHA256 hash in Redis via `OtpStore`
   (TTL = `DurationInMin`, `MaxAttempts` decremented atomically on consume), then publishes
   `EmailOtpCreated` → `SendOtpByEmailConsumer` → `SendEmailOtpSender` (RazorBlade template +
   MailKit SMTP).
2. `POST /auth/register` or `POST /auth/login` verify the OTP (`OtpManager.VerifyAsync`
   normalizes the email first via `ILookupNormalizer`/`KeyNormalizer.NormalizeEmail`), then
   `SessionManager.Create(user, rememberMe)` mints a session.

**Passkeys** (`Handlers/Auth/Passkeys/`): registration requires an authenticated session —
`CreatePasskeyOptionsCommand` returns the options JSON string from
`SignInManager.MakePasskeyCreationOptionsAsync`; `RegisterPasskeyCommand` calls
`PerformPasskeyAttestationAsync` and `UserManager.AddOrUpdatePasskeyAsync`. Attestation
failures return `AuthenticationErrorDescriber.PasskeyAttestationFailed` (a `ValidationError`).

## Session + JWT issuance

- `SessionManager.Create` (`Infrastructure/Authentication/Sessions/`): random
  `TokenSizeInBytes` token (Base64), only `HmacSha256Hasher.Hash(token)` is stored on the
  `Session` row (`SecretHash`), `ExpiresAt` = now + `RememberMeDays`/`DefaultDays`.
- Handlers return `AuthenticatedResponse` carrying `AccessToken`, `AccessTokenExpiresAt`,
  and `[JsonIgnore]`d `SessionToken`/`SessionTokenExpiresAt`.
- The endpoint mapper writes the session cookie via `SessionCookieManager.Set(token, expiresAt)`
  (`LoginEndpointMapper.cs`, `RegisterEndpointMapper.cs`) — the raw token never hits JSON.
- `SessionCookieManager` builds `CookieOptions` from `SessionTokenCookieOptions`
  (`Cookies:SessionToken` layered over `Cookies:Defaults`) with `Domain = Cors:ServerDomain`.
- JWT: `JwtTokenGenerator` emits claims `id`, `sid`, `email`, `security-stamp`, `role`
  (`JwtClaimTypes.cs`). `UserContext` reads `id` (`JwtClaimTypes.NameIdentifier`) for
  `IUserContext.UserId`. Identity is configured with
  `ops.ClaimsIdentity.UserIdClaimType = JwtClaimTypes.NameIdentifier` and schema v3.

## JWT bearer schemes (`Presentation/Shared/Authentication/Jwt/JwtConfigurator.cs`)

Two schemes: `JwtSchemes.AuthenticationScheme` (`"Bearer"`, default; validates lifetime) and
`JwtSchemes.RefreshScheme` (`"Refresh"`; `ValidateLifetime = false` — for refresh flows).
Both write `ApiErrorResult` JSON on challenge/forbidden instead of the default redirect.

## Cross-origin setup — the pitfalls already hit

- Topology: browser app at `app.<domain>`, API at `api.<domain>`, both under
  `Cors:ServerDomain` = `<domain>` (e.g. `streamix.localhost` in dev). Traefik routes
  `api.${DOMAIN}` to the API; the SPA is served separately.
- **Origin ≠ RP ID.** The passkey relying-party ID is `Cors:ServerDomain` (the parent domain),
  while `IdentityPasskeyOptions.ValidateOrigin` requires the request `Origin` header to
  exactly match a `Cors:Origins` entry that has `AllowPasskeys: true` AND
  `context.CrossOrigin == false` semantics — see `IdentityConfigurator.cs`. If passkey
  options/attestation fail with origin errors, check that the exact origin
  (scheme+host+port, no trailing slash, no default port) is listed with `AllowPasskeys`.
- **Cookie domain**: session/passkey cookies are set with `Domain = Cors:ServerDomain` so they
  are shared across `app.`/`api.` subdomains. Changing `ServerDomain` breaks login silently.
- **`ExpireTimeSpan` vs `Cookie.Expiration`**: `PasskeyCookieConfigurator` maps
  `PasskeyCookieOptions.ExpireMinutes` (a `TimeSpan` populated from
  `IdentityPasskeyOptions.AuthenticatorTimeout`, validated to 1–10 min) to
  `CookieAuthenticationOptions.ExpireTimeSpan` — the ticket lifetime. `SessionTokenCookieOptions`
  instead passes an explicit `Expires` instant per cookie via `MapToCookieOptions`. Don't mix
  the two up; sliding expiration is off for the passkey cookie.
- `BaseCookieOptionsValidator` enforces `Secure=true` in Production and when
  `SameSite=None`; dev uses `Secure=false` + `SameSite=Strict`.
- CORS itself is a custom `ICorsPolicyProvider` (`AppCorsPolicyProvider`) that rebuilds a
  policy per request from `Cors:Origins` — origins are exact scheme/host/port matches with
  optional subdomain wildcard support in `ParsedOrigin`. No `*` origins allowed.

## Auth errors

Expected auth failures are `Error` records, not exceptions:
`AuthenticationErrorDescriber` (`Handlers/Auth/Shared/Describers/`) + extension
(`Infrastructure/Authentication/Passkeys/AuthenticationErrorDescriberExtensions.cs`).
`ErrorType.Authentication` → HTTP 401, `Validation` → 400, `NotFound` → 404 via `ToProblem()`.
