using Domain.Identity.Sessions;

namespace Application.Shared.Contracts.Persistence.Sessions;

public interface ISessionStore
{
    void Add(Session session);
}