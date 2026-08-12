using GarageHub.Domain.Inventory;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Domain.Tests;

public sealed class InventoryTests
{
    [Fact]
    public void Purchase_and_usage_change_stock()
    {
        var item = CreateItem();
        item.ApplyMovement(StockMovementType.Purchase, 10);
        item.ApplyMovement(StockMovementType.Usage, 3);
        Assert.Equal(7, item.QuantityOnHand);
    }

    [Fact]
    public void Usage_cannot_make_stock_negative()
    {
        var item = CreateItem();
        item.ApplyMovement(StockMovementType.Purchase, 2);
        Assert.Throws<InvalidOperationException>(() => item.ApplyMovement(StockMovementType.Usage, 3));
        Assert.Equal(2, item.QuantityOnHand);
    }

    [Fact]
    public void Correction_can_reduce_stock_but_not_below_zero()
    {
        var item = CreateItem();
        item.ApplyMovement(StockMovementType.Purchase, 5);
        item.ApplyMovement(StockMovementType.Correction, -2);
        Assert.Equal(3, item.QuantityOnHand);
        Assert.Throws<InvalidOperationException>(() => item.ApplyMovement(StockMovementType.Correction, -4));
    }

    [Fact]
    public void Item_at_minimum_is_low_stock()
    {
        var item = CreateItem();
        item.ApplyMovement(StockMovementType.Purchase, 2);
        Assert.True(item.IsLowStock);
    }

    [Fact]
    public void Selling_price_cannot_be_lower_than_purchase_price()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => InventoryItem.Create(null, "Filter", "F-1", null, 100, 99, 1, null));
    }

    [Fact]
    public void Adding_inventory_to_work_order_increases_parts_total()
    {
        var workOrder = WorkOrder.CreateFromAppointment("WO-TEST", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, "Issue", 1, Guid.NewGuid());
        var part = workOrder.AddInventoryItem(Guid.NewGuid(), "Filter", 2, 1500);
        Assert.Equal(3000, part.TotalPrice);
        Assert.Equal(3000, workOrder.PartsTotal);
    }

    private static InventoryItem CreateItem() => InventoryItem.Create(null, "Oil filter", "OF-1", "Filter", 1000, 1500, 2, "A-1");
}
