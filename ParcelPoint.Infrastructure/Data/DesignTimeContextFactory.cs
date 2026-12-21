using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ParcelPoint.Infrastructure.Data;

// Використовується командою dotnet ef для створення міграцій
public class DesignTimeContextFactory : IDesignTimeDbContextFactory<ParcelPointContext>
{
    public ParcelPointContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ParcelPointContext>()
            .UseSqlite(DbPaths.DefaultConnectionString)
            .Options;
        return new ParcelPointContext(options);
    }
}
