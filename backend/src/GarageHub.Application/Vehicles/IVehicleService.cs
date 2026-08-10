using GarageHub.Contracts.Common;
using GarageHub.Contracts.Vehicles;

namespace GarageHub.Application.Vehicles;

public interface IVehicleService
{
    Task<PagedResponse<VehicleListItemResponse>> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        Guid? customerId,
        CancellationToken cancellationToken);
    Task<VehicleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateVehicleRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateVehicleRequest request, CancellationToken cancellationToken);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken);
}
