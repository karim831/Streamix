namespace Application.Shared.Contracts.Persistence.UnitOfWork;

public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct);
}