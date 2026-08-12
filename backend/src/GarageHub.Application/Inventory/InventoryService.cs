using FluentValidation;
using GarageHub.Application.Common.Caching;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.WorkOrders;
using GarageHub.Contracts.Common;
using GarageHub.Contracts.Inventory;
using GarageHub.Domain.Inventory;

namespace GarageHub.Application.Inventory;

internal sealed class InventoryService(
    IInventoryRepository repository,
    IWorkOrderRepository workOrderRepository,
    ICacheService cache,
    IValidator<CreateInventoryItemRequest> createValidator,
    IValidator<UpdateInventoryItemRequest> updateValidator,
    IValidator<CreateStockMovementRequest> movementValidator,
    IValidator<CreateSupplierRequest> supplierValidator,
    IValidator<UseInventoryItemRequest> usageValidator) : IInventoryService
{
    public async Task<PagedResponse<InventoryItemResponse>> GetPageAsync(int page, int pageSize, string? search, bool lowStockOnly, Guid? supplierId, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        if (!lowStockOnly)
            return await LoadPageAsync(page, pageSize, search, false, supplierId, cancellationToken);

        var version = await CachePolicy.GetVersionAsync(cache, CacheKeys.LowStockListVersion, cancellationToken);
        var key = CacheKeys.LowStockPage(version, page, pageSize, search, supplierId);
        return await cache.GetOrCreateAsync(
            key,
            token => LoadPageAsync(page, pageSize, search, true, supplierId, token),
            CachePolicy.LowStockExpiration,
            cancellationToken);
    }

    public async Task<InventoryItemResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Map(await GetRequiredAsync(id, cancellationToken));

    public async Task<IReadOnlyList<StockMovementResponse>> GetMovementsAsync(Guid itemId, CancellationToken cancellationToken)
    {
        _ = await GetRequiredAsync(itemId, cancellationToken);
        return (await repository.GetMovementsAsync(itemId, cancellationToken)).Select(movement => new StockMovementResponse(
            movement.Id, movement.Type.ToString(), movement.Quantity, movement.Reason, movement.WorkOrderId,
            $"{movement.CreatedByUser.LastName} {movement.CreatedByUser.FirstName}", movement.CreatedAt)).ToArray();
    }

    public async Task<Guid> CreateAsync(CreateInventoryItemRequest request, Guid userId, CancellationToken cancellationToken)
    {
        await ValidateAsync(createValidator, request, cancellationToken);
        await EnsureSupplierAsync(request.SupplierId, cancellationToken);
        await EnsurePartNumberUniqueAsync(request.PartNumber, null, cancellationToken);
        var item = InventoryItem.Create(request.SupplierId, request.Name, request.PartNumber, request.Category,
            request.PurchasePrice, request.SellingPrice, request.MinimumQuantity, request.Location);
        await repository.AddInventoryItemAsync(item, cancellationToken);
        if (request.QuantityOnHand > 0)
        {
            item.ApplyMovement(StockMovementType.Correction, request.QuantityOnHand);
            await repository.AddMovementAsync(StockMovement.Create(item.Id, null, StockMovementType.Correction,
                request.QuantityOnHand, "Initial stock", userId), cancellationToken);
        }
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.LowStockListVersion, cancellationToken);
        return item.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateInventoryItemRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);
        await EnsureSupplierAsync(request.SupplierId, cancellationToken);
        await EnsurePartNumberUniqueAsync(request.PartNumber, id, cancellationToken);
        var item = await GetRequiredAsync(id, cancellationToken);
        item.Update(request.SupplierId, request.Name, request.PartNumber, request.Category,
            request.PurchasePrice, request.SellingPrice, request.MinimumQuantity, request.Location);
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.LowStockListVersion, cancellationToken);
    }

    public async Task AddMovementAsync(Guid id, CreateStockMovementRequest request, Guid userId, CancellationToken cancellationToken)
    {
        await ValidateAsync(movementValidator, request, cancellationToken);
        var type = Enum.Parse<StockMovementType>(request.Type, true);
        if (type == StockMovementType.Usage)
            throw new ConflictException("Stock usage must be recorded through a work order.");
        var item = await GetRequiredAsync(id, cancellationToken);
        try { item.ApplyMovement(type, request.Quantity); }
        catch (InvalidOperationException exception) { throw new ConflictException(exception.Message); }
        await repository.AddMovementAsync(StockMovement.Create(id, null, type, request.Quantity, request.Reason, userId), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.LowStockListVersion, cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierResponse>> GetSuppliersAsync(CancellationToken cancellationToken) =>
        (await repository.GetSuppliersAsync(cancellationToken)).Select(supplier => new SupplierResponse(supplier.Id, supplier.Name,
            supplier.Email, supplier.PhoneNumber, supplier.Address, supplier.Notes, supplier.CreatedAt)).ToArray();

    public async Task<Guid> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(supplierValidator, request, cancellationToken);
        var supplier = Supplier.Create(request.Name, request.Email, request.PhoneNumber, request.Address, request.Notes);
        await repository.AddSupplierAsync(supplier, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return supplier.Id;
    }

    public async Task UseOnWorkOrderAsync(Guid workOrderId, UseInventoryItemRequest request, Guid userId, bool isMechanic, CancellationToken cancellationToken)
    {
        await ValidateAsync(usageValidator, request, cancellationToken);
        var workOrder = await workOrderRepository.GetByIdAsync(workOrderId, cancellationToken)
            ?? throw new NotFoundException($"Work order '{workOrderId}' was not found.");
        if (isMechanic && workOrder.AssignedMechanicId != userId)
            throw new NotFoundException($"Work order '{workOrderId}' was not found.");
        var item = await GetRequiredAsync(request.InventoryItemId, cancellationToken);
        try
        {
            item.ApplyMovement(StockMovementType.Usage, request.Quantity);
            var workOrderItem = workOrder.AddInventoryItem(item.Id, item.Name, request.Quantity, item.SellingPrice);
            await workOrderRepository.AddWorkOrderItemAsync(workOrderItem, cancellationToken);
        }
        catch (InvalidOperationException exception) { throw new ConflictException(exception.Message); }

        await repository.AddMovementAsync(StockMovement.Create(item.Id, workOrderId, StockMovementType.Usage,
            request.Quantity, $"Used on {workOrder.WorkOrderNumber}", userId), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.LowStockListVersion, cancellationToken);
    }

    private async Task<PagedResponse<InventoryItemResponse>> LoadPageAsync(
        int page,
        int pageSize,
        string? search,
        bool lowStockOnly,
        Guid? supplierId,
        CancellationToken cancellationToken)
    {
        var (items, count) = await repository.GetPageAsync(
            page, pageSize, search, lowStockOnly, supplierId, cancellationToken);
        return new PagedResponse<InventoryItemResponse>(
            items.Select(Map).ToArray(),
            page,
            pageSize,
            count,
            (int)Math.Ceiling(count / (double)pageSize));
    }

    private async Task<InventoryItem> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"Inventory item '{id}' was not found.");

    private async Task EnsureSupplierAsync(Guid? id, CancellationToken cancellationToken)
    {
        if (id.HasValue && await repository.GetSupplierByIdAsync(id.Value, cancellationToken) is null)
            throw new NotFoundException($"Supplier '{id}' was not found.");
    }

    private async Task EnsurePartNumberUniqueAsync(string? partNumber, Guid? exceptId, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(partNumber) && await repository.PartNumberExistsAsync(partNumber.Trim().ToUpperInvariant(), exceptId, cancellationToken))
            throw new ConflictException($"Inventory item part number '{partNumber}' already exists.");
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T model, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(model, cancellationToken);
        if (!result.IsValid) throw new RequestValidationException(result.Errors);
    }

    private static InventoryItemResponse Map(InventoryItem item) => new(item.Id, item.SupplierId, item.Supplier?.Name,
        item.Name, item.PartNumber, item.Category, item.PurchasePrice, item.SellingPrice, item.QuantityOnHand,
        item.MinimumQuantity, item.Location, item.IsLowStock, item.CreatedAt, item.UpdatedAt);
}
