using Application.Shared.Contracts.Persistence.UnitOfWork;
using Infrastructure.Persistence.PgSql.Contexts;

namespace Infrastructure.Persistence.Transactions;

internal sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => context.SaveChangesAsync(ct);
    

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(ct);
        return new Transaction(transaction, context);
    }
}