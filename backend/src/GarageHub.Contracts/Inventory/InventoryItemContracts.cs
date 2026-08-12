namespace GarageHub.Contracts.Inventory;

public sealed record CreateInventoryItemRequest(Guid? SupplierId, string Name, string? PartNumber, string? Category,
    decimal PurchasePrice, decimal SellingPrice, decimal QuantityOnHand, decimal MinimumQuantity, string? Location);
public sealed record UpdateInventoryItemRequest(Guid? SupplierId, string Name, string? PartNumber, string? Category,
    decimal PurchasePrice, decimal SellingPrice, decimal MinimumQuantity, string? Location);
public sealed record CreatedInventoryItemResponse(Guid Id);
public sealed record InventoryItemResponse(Guid Id, Guid? SupplierId, string? SupplierName, string Name, string? PartNumber,
    string? Category, decimal PurchasePrice, decimal SellingPrice, decimal QuantityOnHand, decimal MinimumQuantity,
    string? Location, bool IsLowStock, DateTime CreatedAt, DateTime? UpdatedAt);
