using GarageHub.Domain.Common;

namespace GarageHub.Domain.Inventory;

public sealed class InventoryItem : Entity
{
    private InventoryItem() { }

    private InventoryItem(Guid? supplierId, string name, string? partNumber, string? category,
        decimal purchasePrice, decimal sellingPrice, decimal minimumQuantity, string? location)
    {
        EnsureValid(name, purchasePrice, sellingPrice, minimumQuantity);
        SupplierId = supplierId;
        Name = name.Trim();
        PartNumber = Normalize(partNumber)?.ToUpperInvariant();
        Category = Normalize(category);
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        MinimumQuantity = minimumQuantity;
        Location = Normalize(location);
        CreatedAt = DateTime.UtcNow;
    }

    public Guid? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? PartNumber { get; private set; }
    public string? Category { get; private set; }
    public decimal PurchasePrice { get; private set; }
    public decimal SellingPrice { get; private set; }
    public decimal QuantityOnHand { get; private set; }
    public decimal MinimumQuantity { get; private set; }
    public string? Location { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public bool IsLowStock => QuantityOnHand <= MinimumQuantity;

    public static InventoryItem Create(Guid? supplierId, string name, string? partNumber, string? category,
        decimal purchasePrice, decimal sellingPrice, decimal minimumQuantity, string? location) =>
        new(supplierId, name, partNumber, category, purchasePrice, sellingPrice, minimumQuantity, location);

    public void Update(Guid? supplierId, string name, string? partNumber, string? category,
        decimal purchasePrice, decimal sellingPrice, decimal minimumQuantity, string? location)
    {
        EnsureValid(name, purchasePrice, sellingPrice, minimumQuantity);
        SupplierId = supplierId;
        Name = name.Trim();
        PartNumber = Normalize(partNumber)?.ToUpperInvariant();
        Category = Normalize(category);
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        MinimumQuantity = minimumQuantity;
        Location = Normalize(location);
        UpdatedAt = DateTime.UtcNow;
    }

    public void ApplyMovement(StockMovementType type, decimal quantity)
    {
        if (quantity == 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (type != StockMovementType.Correction && quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));

        var delta = type switch
        {
            StockMovementType.Purchase => quantity,
            StockMovementType.Return => quantity,
            StockMovementType.Usage => -quantity,
            StockMovementType.Correction => quantity,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };
        if (QuantityOnHand + delta < 0)
            throw new InvalidOperationException("Insufficient stock for this movement.");

        QuantityOnHand += delta;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void EnsureValid(string name, decimal purchasePrice, decimal sellingPrice, decimal minimumQuantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (purchasePrice < 0) throw new ArgumentOutOfRangeException(nameof(purchasePrice));
        if (sellingPrice < purchasePrice) throw new ArgumentOutOfRangeException(nameof(sellingPrice));
        if (minimumQuantity < 0) throw new ArgumentOutOfRangeException(nameof(minimumQuantity));
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
