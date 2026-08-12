using GarageHub.Domain.Common;
using GarageHub.Domain.Customers;
using GarageHub.Domain.Users;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Domain.Invoices;

public sealed class Invoice : Entity
{
    private readonly List<InvoiceItem> _items = [];
    private Invoice() { }

    private Invoice(string invoiceNumber, Guid workOrderId, Guid customerId, decimal vatRate, Guid createdByUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(invoiceNumber);
        if (vatRate is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(vatRate));
        InvoiceNumber = invoiceNumber.Trim();
        WorkOrderId = workOrderId;
        CustomerId = customerId;
        VatRate = vatRate;
        CreatedByUserId = createdByUserId;
        Status = InvoiceStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public string InvoiceNumber { get; private set; } = string.Empty;
    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; private set; } = null!;
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public InvoiceStatus Status { get; private set; }
    public decimal NetAmount { get; private set; }
    public decimal VatRate { get; private set; }
    public decimal VatAmount { get; private set; }
    public decimal GrossAmount { get; private set; }
    public DateTime? IssuedAt { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<InvoiceItem> Items => _items;

    public static Invoice Create(string number, Guid workOrderId, Guid customerId, decimal vatRate, Guid createdByUserId) =>
        new(number, workOrderId, customerId, vatRate, createdByUserId);

    public InvoiceItem AddItem(string description, decimal quantity, decimal unitPrice)
    {
        if (Status != InvoiceStatus.Draft) throw new InvalidOperationException("Only a draft invoice can be modified.");
        var item = InvoiceItem.Create(Id, description, quantity, unitPrice, VatRate);
        _items.Add(item);
        Recalculate();
        return item;
    }

    public bool CanChangeStatusTo(InvoiceStatus next) => Status switch
    {
        InvoiceStatus.Draft => next is InvoiceStatus.Issued or InvoiceStatus.Cancelled,
        InvoiceStatus.Issued => next is InvoiceStatus.Paid or InvoiceStatus.Cancelled,
        _ => false,
    };

    public void ChangeStatus(InvoiceStatus next)
    {
        if (!CanChangeStatusTo(next))
            throw new InvalidOperationException($"Invoice status cannot change from '{Status}' to '{next}'.");
        Status = next;
        if (next == InvoiceStatus.Issued) IssuedAt = DateTime.UtcNow;
        if (next == InvoiceStatus.Paid) PaidAt = DateTime.UtcNow;
    }

    private void Recalculate()
    {
        NetAmount = _items.Sum(item => item.NetAmount);
        VatAmount = _items.Sum(item => item.VatAmount);
        GrossAmount = NetAmount + VatAmount;
    }
}
