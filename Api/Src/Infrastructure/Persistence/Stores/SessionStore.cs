using Application.Shared.Contracts.Persistence.Sessions;
using Domain.Identity.Sessions;
using Infrastructure.Persistence.Contexts;

namespace Infrastructure.Persistence.Stores;

internal sealed class SessionStore(AppDbContext context) : ISessionStore
{
    public void Add(Session session)
    {
        context.Set<Session>()
            .Add(session);
    }
}