using Infrastructure.Persistence.PgSql.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Shared.Database;

public static class DatabaseMigrationExtensions
{
    public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();

        return app;
    }
}