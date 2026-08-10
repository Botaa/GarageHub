using GarageHub.Domain.Vehicles;

namespace GarageHub.Application.Vehicles;

public interface IVehicleRepository
{
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        Guid? customerId,
        CancellationToken cancellationToken);

    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ActiveLicensePlateExistsAsync(
        string licensePlate,
        Guid? excludedVehicleId,
        CancellationToken cancellationToken);
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
