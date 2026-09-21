using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence.PgSql.Contexts;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var pgPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
            ?? throw new InvalidOperationException("POSTGRES_PASSWORD is not configured.");
        
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseNpgsql(
            "Server=localhost;" +
            "Port=5432;Database=Streamix;" +
            "User Id=sa;" +
            $"Password={pgPassword};" +
            "TrustServerCertificate=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}