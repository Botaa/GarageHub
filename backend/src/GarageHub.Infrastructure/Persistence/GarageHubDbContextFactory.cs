using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GarageHub.Infrastructure.Persistence;

internal sealed class GarageHubDbContextFactory : IDesignTimeDbContextFactory<GarageHubDbContext>
{
    public GarageHubDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("GARAGEHUB_DATABASE")
            ?? "Host=localhost;Port=5432;Database=garagehub;Username=garagehub;Password=garagehub-local";

        var options = new DbContextOptionsBuilder<GarageHubDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new GarageHubDbContext(options);
    }
}
