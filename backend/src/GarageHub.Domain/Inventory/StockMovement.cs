using GarageHub.Domain.Common;
using GarageHub.Domain.Users;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Domain.Inventory;

public sealed class StockMovement : Entity
{
    private StockMovement() { }

    private StockMovement(Guid inventoryItemId, Guid? workOrderId, StockMovementType type,
        decimal quantity, string? reason, Guid createdByUserId)
    {
        InventoryItemId = inventoryItemId;
        WorkOrderId = workOrderId;
        Type = type;
        Quantity = quantity;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        CreatedByUserId = createdByUserId;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid InventoryItemId { get; private set; }
    public InventoryItem InventoryItem { get; private set; } = null!;
    public Guid? WorkOrderId { get; private set; }
    public WorkOrder? WorkOrder { get; private set; }
    public StockMovementType Type { get; private set; }
    public decimal Quantity { get; private set; }
    public string? Reason { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    public static StockMovement Create(Guid inventoryItemId, Guid? workOrderId, StockMovementType type,
        decimal quantity, string? reason, Guid createdByUserId) =>
        new(inventoryItemId, workOrderId, type, quantity, reason, createdByUserId);
}
