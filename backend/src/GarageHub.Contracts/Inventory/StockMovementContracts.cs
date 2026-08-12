namespace GarageHub.Contracts.Inventory;

public sealed record CreateStockMovementRequest(string Type, decimal Quantity, string? Reason);
public sealed record StockMovementResponse(Guid Id, string Type, decimal Quantity, string? Reason,
    Guid? WorkOrderId, string CreatedByName, DateTime CreatedAt);
public sealed record UseInventoryItemRequest(Guid InventoryItemId, decimal Quantity);
public sealed record WorkOrderItemResponse(Guid Id, Guid InventoryItemId, string Description, decimal Quantity,
    decimal UnitPrice, decimal TotalPrice, DateTime CreatedAt);
