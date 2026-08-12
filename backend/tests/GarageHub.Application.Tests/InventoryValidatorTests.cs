using GarageHub.Application.Inventory;
using GarageHub.Contracts.Inventory;

namespace GarageHub.Application.Tests;

public sealed class InventoryValidatorTests
{
    [Fact]
    public async Task Item_rejects_negative_stock_and_invalid_margin()
    {
        var request = new CreateInventoryItemRequest(null, "Part", null, null, 100, 50, -1, 0, null);
        var result = await new CreateInventoryItemRequestValidator().ValidateAsync(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.SellingPrice));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.QuantityOnHand));
    }

    [Theory]
    [InlineData("Purchase", 2, true)]
    [InlineData("Correction", -2, true)]
    [InlineData("Usage", -2, false)]
    [InlineData("Unknown", 2, false)]
    public async Task Movement_validates_type_and_quantity(string type, decimal quantity, bool expected)
    {
        var result = await new CreateStockMovementRequestValidator().ValidateAsync(new CreateStockMovementRequest(type, quantity, null));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public async Task Work_order_usage_requires_positive_quantity()
    {
        var result = await new UseInventoryItemRequestValidator().ValidateAsync(new UseInventoryItemRequest(Guid.NewGuid(), 0));
        Assert.False(result.IsValid);
    }
}
