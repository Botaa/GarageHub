using GarageHub.Domain.Common;

namespace GarageHub.Domain.Invoices;

public sealed class InvoiceItem : Entity
{
    private InvoiceItem() { }

    private InvoiceItem(Guid invoiceId, string description, decimal quantity, decimal unitPrice, decimal vatRate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (vatRate is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(vatRate));
        InvoiceId = invoiceId;
        Description = description.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        NetAmount = decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
        VatAmount = decimal.Round(NetAmount * vatRate / 100m, 2, MidpointRounding.AwayFromZero);
        GrossAmount = NetAmount + VatAmount;
    }

    public Guid InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal NetAmount { get; private set; }
    public decimal VatAmount { get; private set; }
    public decimal GrossAmount { get; private set; }

    internal static InvoiceItem Create(Guid invoiceId, string description, decimal quantity, decimal unitPrice, decimal vatRate) =>
        new(invoiceId, description, quantity, unitPrice, vatRate);
}
