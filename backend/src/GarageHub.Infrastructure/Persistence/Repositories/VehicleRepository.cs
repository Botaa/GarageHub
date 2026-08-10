using GarageHub.Application.Vehicles;
using GarageHub.Domain.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class VehicleRepository(GarageHubDbContext dbContext) : IVehicleRepository
{
    public async Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        Guid? customerId,
        CancellationToken cancellationToken)
    {
        IQueryable<Vehicle> query = dbContext.Vehicles
            .AsNoTracking()
            .Include(vehicle => vehicle.Customer);

        if (customerId.HasValue)
        {
            query = query.Where(vehicle => vehicle.CustomerId == customerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(vehicle =>
                EF.Functions.ILike(vehicle.LicensePlate, $"%{term}%") ||
                (vehicle.Vin != null && EF.Functions.ILike(vehicle.Vin, $"%{term}%")) ||
                EF.Functions.ILike(vehicle.Make, $"%{term}%") ||
                EF.Functions.ILike(vehicle.Model, $"%{term}%") ||
                EF.Functions.ILike(vehicle.Customer.FirstName, $"%{term}%") ||
                EF.Functions.ILike(vehicle.Customer.LastName, $"%{term}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(vehicle => vehicle.LicensePlate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Vehicles
            .Include(vehicle => vehicle.Customer)
            .SingleOrDefaultAsync(vehicle => vehicle.Id == id, cancellationToken);

    public Task<bool> ActiveLicensePlateExistsAsync(
        string licensePlate,
        Guid? excludedVehicleId,
        CancellationToken cancellationToken) =>
        dbContext.Vehicles.AnyAsync(vehicle =>
            vehicle.LicensePlate == licensePlate &&
            (!excludedVehicleId.HasValue || vehicle.Id != excludedVehicleId.Value),
            cancellationToken);

    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        await dbContext.Vehicles.AddAsync(vehicle, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
