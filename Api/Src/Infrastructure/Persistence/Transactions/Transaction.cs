using Application.Shared.Contracts.Persistence.UnitOfWork;
using Infrastructure.Persistence.PgSql.Contexts;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Transactions;

internal sealed class Transaction(
    IDbContextTransaction transaction,
    AppDbContext context) : ITransaction
{
    private bool _committed;
    
    public async Task CommitAsync(CancellationToken ct)
    {
        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        _committed = true;
    }
 
    public async ValueTask DisposeAsync()
    {
        if (!_committed)
            await transaction.RollbackAsync();

        await transaction.DisposeAsync();
    }

}