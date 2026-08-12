using GarageHub.Domain.Common;
using GarageHub.Domain.Inventory;

namespace GarageHub.Domain.WorkOrders;

public sealed class WorkOrderItem : Entity
{
    private WorkOrderItem() { }

    private WorkOrderItem(Guid workOrderId, Guid inventoryItemId, string description, decimal quantity, decimal unitPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        WorkOrderId = workOrderId;
        InventoryItemId = inventoryItemId;
        Description = description.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; private set; } = null!;
    public Guid InventoryItemId { get; private set; }
    public InventoryItem InventoryItem { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    public DateTime CreatedAt { get; private set; }

    internal static WorkOrderItem Create(Guid workOrderId, Guid inventoryItemId, string description, decimal quantity, decimal unitPrice) =>
        new(workOrderId, inventoryItemId, description, quantity, unitPrice);
}
