using GarageHub.Domain.Inventory;

namespace GarageHub.Application.Inventory;

public interface IInventoryRepository
{
    Task<(IReadOnlyList<InventoryItem> Items, int TotalCount)> GetPageAsync(int page, int pageSize, string? search, bool lowStockOnly, Guid? supplierId, CancellationToken cancellationToken);
    Task<InventoryItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> PartNumberExistsAsync(string partNumber, Guid? exceptId, CancellationToken cancellationToken);
    Task<IReadOnlyList<StockMovement>> GetMovementsAsync(Guid inventoryItemId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Supplier>> GetSuppliersAsync(CancellationToken cancellationToken);
    Task<Supplier?> GetSupplierByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddInventoryItemAsync(InventoryItem item, CancellationToken cancellationToken);
    Task AddSupplierAsync(Supplier supplier, CancellationToken cancellationToken);
    Task AddMovementAsync(StockMovement movement, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
