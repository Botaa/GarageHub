using GarageHub.Domain.Customers;
using GarageHub.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence;

public sealed class GarageHubDbContext(DbContextOptions<GarageHubDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GarageHubDbContext).Assembly);
    }
}
