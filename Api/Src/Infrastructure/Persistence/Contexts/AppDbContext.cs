using System.Data;
using System.Data.Common;
using Domain.Identity.Users;
using Humanizer;
using MassTransit;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyRef.Ref);
        
        modelBuilder.AddOutboxMessageEntity(tb => tb.ToTable(nameof(OutboxMessage).Pluralize(), "outbox"));
        modelBuilder.AddInboxStateEntity(tb => tb.ToTable(nameof(InboxState).Pluralize(), "outbox"));
        modelBuilder.AddOutboxStateEntity(tb => tb.ToTable(nameof(OutboxState).Pluralize(), "outbox"));
    }
};