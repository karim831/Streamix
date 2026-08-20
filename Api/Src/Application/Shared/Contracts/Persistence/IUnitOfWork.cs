namespace Application.Shared.Contracts.Persistence;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}