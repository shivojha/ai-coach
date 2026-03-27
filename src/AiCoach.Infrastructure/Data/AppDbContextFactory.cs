using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AiCoach.Infrastructure.Data;

/// <summary>
/// Used by EF Core tooling (migrations) at design time only.
/// Not used at runtime.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=aicoach;Username=aicoach;Password=aicoach_dev",
                npgsql => npgsql.UseVector())
            .Options;

        return new AppDbContext(options);
    }
}
