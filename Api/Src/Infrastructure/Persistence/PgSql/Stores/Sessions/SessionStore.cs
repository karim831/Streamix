using Domain.Identity.Sessions;
using Infrastructure.Persistence.PgSql.Contexts;

namespace Infrastructure.Persistence.PgSql.Stores.Sessions;

internal sealed class SessionStore(AppDbContext context)
{
    public void Add(Session session)
    {
        context.Set<Session>()
            .Add(session);
    }
}