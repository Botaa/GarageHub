using GarageHub.Domain.Common;
using GarageHub.Domain.Customers;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Domain.Notifications;

public sealed class Notification : Entity
{
    private Notification() { }

    private Notification(Guid customerId, Guid workOrderId, string title, string message)
    {
        CustomerId = customerId;
        WorkOrderId = workOrderId;
        Type = "InApp";
        Title = title;
        Message = message;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; private set; } = null!;
    public string Type { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    public static Notification WorkOrderReady(Guid customerId, Guid workOrderId, string workOrderNumber) =>
        new(customerId, workOrderId, "A jármű átvehető", $"A(z) {workOrderNumber} számú munkalap elkészült.");
}
