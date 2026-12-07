---
name: persistence-and-messaging
description: Covers data access in the Streamix API — EF Core AppDbContext conventions, entity configurations, migrations workflow, IUnitOfWork/ITransaction usage in handlers, Redis stores, and MassTransit consumers with the EF Core outbox. Use when adding entities, stores, migrations, background messages, or changing how handlers persist data.
---

# Persistence and messaging

## EF Core (PostgreSQL)

- `AppDbContext` (`Infrastructure/Persistence/PgSql/Contexts/AppDbContext.cs`) extends
  `IdentityDbContext<User, IdentityRole<Guid>, Guid>` and calls
  `modelBuilder.ApplyConfigurationsFromAssembly(AssemblyRef.Ref)` — entity configurations are
  discovered by convention, nothing to register.
- Table names are pluralized via Humanizer: `builder.ToTable(nameof(Session).Pluralize())`
  (`SessionConfiguration.cs`) or `nameof(X).Pluralize()` in `AppDbContext` for MassTransit
  entities (outbox/inbox/outbox-state tables live in the `outbox` schema).
- Write one `IEntityTypeConfiguration<T>` per entity in
  `Persistence/PgSql/EntityConfigurations/` (`UserConfiguration.cs`, `SessionConfiguration.cs`).
- `Otp` is **not** an EF entity — it lives in Redis (see below). Don't add it to the context.
- `AppUserStore` (`Persistence/PgSql/Stores/AppUserStore.cs`) extends EF `UserStore` with
  `AutoSaveChanges = false` — handlers MUST call `IUnitOfWork.SaveChangesAsync(ct)` after
  `UserManager`/store mutations or nothing is persisted.

## Unit of work in handlers

Contract: `IUnitOfWork` / `ITransaction` in `Application/Shared/Contracts/Persistence/UnitOfWork/`.
Implementation wraps `AppDbContext` (`Infrastructure/Persistence/Transactions/`).

```csharp
// RegisterPasskeyCommandHandler.cs
await unitOfWork.SaveChangesAsync(ct);

// For multi-write atomicity:
await using var tx = await unitOfWork.BeginTransactionAsync(ct);
// ... writes ...
await tx.CommitAsync(ct);   // SaveChangesAsync + CommitAsync; DisposeAsync rolls back if uncommitted
```

Inject `IUnitOfWork` (scoped) — never `AppDbContext` directly in Application code.

## Migrations

- Migrations live in `Infrastructure/Persistence/PgSql/Migrations/` (timestamped `*_Name.cs`
  + `.Designer.cs` + `AppDbContextModelSnapshot.cs`).
- `Microsoft.EntityFrameworkCore.Design` is referenced by `Presentation.csproj`; the startup
  project is Presentation, the migrations project is Infrastructure. Standard command:
  ```
  dotnet ef migrations add <Name> --project Src/Infrastructure --startup-project Src/Presentation
  ```
  (No dotnet-tools manifest or docs exist — this is the inferred invocation; verify locally.)
- `Program.cs` calls `app.MigrateDatabaseAsync()` **only in Development**
  (`Shared/Database/DatabaseMigrationExtensions.cs` → `context.Database.MigrateAsync()`).
  In Docker, `ASPNETCORE_ENVIRONMENT=Development` is set, so migrations also auto-apply there.

## Redis

- `RedisConnectionConfigurator` registers a singleton `IConnectionMultiplexer` from the
  `Redis` connection string (`ConnectionStrings.Redis = "Redis"`).
- Stores are plain scoped classes taking the multiplexer, e.g. `OtpStore`
  (`Persistence/Redis/Stores/OtpStore.cs`): key prefix `"otp"`, hash fields for
  `CodeHash`/`ExpiresAt`/`MaxAttempts`, Redis transactions (`CreateTransaction`,
  `Condition.KeyExists`) for atomic consume, `KeyExpireAsync` for TTL.
- Pattern: store short-lived security material (OTP codes, hashed) in Redis; durable domain
  data in Postgres.

## MassTransit messaging

- `MessagingConfigurator` (`Infrastructure/Messaging/MessagingConfigurator.cs`):
  `AddMassTransit` scans consumers from **both** `Infrastructure` and `Application`
  assemblies, kebab-case endpoint names, RabbitMQ host from `GetConnectionString("rabbitmq")`
  (`MessageBroker.Name`), and EF Core outbox via `AddEntityFrameworkOutbox<AppDbContext>` +
  `UseEntityFrameworkOutbox` per endpoint.
- **Publishing**: inject `IPublishEndpoint` in a handler and `Publish` the message, then
  `unitOfWork.SaveChangesAsync(ct)` — the outbox row is written in the same transaction
  (see `CreateEmailOtpCommandHandler.cs`).
- **Messages**: plain records in `Application/Messaging/<Area>/` (e.g. `EmailOtpCreated.cs`).
- **Consumers**: `IConsumer<T>` in `Application/Messaging/` (they may use Application
  contracts like `IEmailSender<>`).
- **Consumer configuration**: optional `ConsumerDefinition<TConsumer>` in
  `Infrastructure/Messaging/` — e.g. `SendOtpByEmailDefinition.cs` sets
  `DiscardFaultedMessages()`, a circuit breaker, and `UseMessageRetry` that only
  `Handle<TransientEmailException>()` (transient vs permanent errors — permanent faults are
  discarded, not retried).
- Consumers are auto-discovered; a `ConsumerDefinition` is picked up by naming convention
  (`<ConsumerName>Definition`).

## Dapper

`Dapper` is referenced in `Infrastructure.csproj` but **no code uses it**. Don't assume a
Dapper precedent exists; EF Core is the only used data-access path today.
