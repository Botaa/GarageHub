using GarageHub.Contracts.Common;
using GarageHub.Contracts.Inventory;

namespace GarageHub.Application.Inventory;

public interface IInventoryService
{
    Task<PagedResponse<InventoryItemResponse>> GetPageAsync(int page, int pageSize, string? search, bool lowStockOnly, Guid? supplierId, CancellationToken cancellationToken);
    Task<InventoryItemResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<StockMovementResponse>> GetMovementsAsync(Guid itemId, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateInventoryItemRequest request, Guid userId, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateInventoryItemRequest request, CancellationToken cancellationToken);
    Task AddMovementAsync(Guid id, CreateStockMovementRequest request, Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<SupplierResponse>> GetSuppliersAsync(CancellationToken cancellationToken);
    Task<Guid> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken cancellationToken);
    Task UseOnWorkOrderAsync(Guid workOrderId, UseInventoryItemRequest request, Guid userId, bool isMechanic, CancellationToken cancellationToken);
}
