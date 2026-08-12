using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.Inventory;
using GarageHub.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class InventoryRepository(GarageHubDbContext dbContext) : IInventoryRepository
{
    public async Task<(IReadOnlyList<InventoryItem> Items, int TotalCount)> GetPageAsync(int page, int pageSize,
        string? search, bool lowStockOnly, Guid? supplierId, CancellationToken cancellationToken)
    {
        IQueryable<InventoryItem> query = dbContext.InventoryItems.AsNoTracking().Include(item => item.Supplier);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(item => EF.Functions.ILike(item.Name, $"%{term}%") ||
                (item.PartNumber != null && EF.Functions.ILike(item.PartNumber, $"%{term}%")) ||
                (item.Category != null && EF.Functions.ILike(item.Category, $"%{term}%")));
        }
        if (lowStockOnly) query = query.Where(item => item.QuantityOnHand <= item.MinimumQuantity);
        if (supplierId.HasValue) query = query.Where(item => item.SupplierId == supplierId.Value);
        var count = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, count);
    }

    public Task<InventoryItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.InventoryItems.Include(item => item.Supplier).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> PartNumberExistsAsync(string partNumber, Guid? exceptId, CancellationToken cancellationToken) =>
        dbContext.InventoryItems.AnyAsync(item => item.PartNumber == partNumber && (!exceptId.HasValue || item.Id != exceptId.Value), cancellationToken);

    public async Task<IReadOnlyList<StockMovement>> GetMovementsAsync(Guid inventoryItemId, CancellationToken cancellationToken) =>
        await dbContext.StockMovements.AsNoTracking().Include(movement => movement.CreatedByUser)
            .Where(movement => movement.InventoryItemId == inventoryItemId).OrderByDescending(movement => movement.CreatedAt)
            .Take(100).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Supplier>> GetSuppliersAsync(CancellationToken cancellationToken) =>
        await dbContext.Suppliers.AsNoTracking().OrderBy(supplier => supplier.Name).ToListAsync(cancellationToken);

    public Task<Supplier?> GetSupplierByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Suppliers.SingleOrDefaultAsync(supplier => supplier.Id == id, cancellationToken);

    public async Task AddInventoryItemAsync(InventoryItem item, CancellationToken cancellationToken) => await dbContext.InventoryItems.AddAsync(item, cancellationToken);
    public async Task AddSupplierAsync(Supplier supplier, CancellationToken cancellationToken) => await dbContext.Suppliers.AddAsync(supplier, cancellationToken);
    public async Task AddMovementAsync(StockMovement movement, CancellationToken cancellationToken) => await dbContext.StockMovements.AddAsync(movement, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try { await dbContext.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException) { throw new ConflictException("The inventory changed concurrently. Refresh and try again."); }
    }
}
