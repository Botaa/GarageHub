using GarageHub.Domain.Common;
using GarageHub.Domain.Users;

namespace GarageHub.Domain.WorkOrders;

public sealed class WorkOrderStatusHistory : Entity
{
    private WorkOrderStatusHistory() { }

    private WorkOrderStatusHistory(Guid workOrderId, WorkOrderStatus? fromStatus, WorkOrderStatus toStatus, Guid changedByUserId)
    {
        WorkOrderId = workOrderId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        ChangedByUserId = changedByUserId;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; private set; } = null!;
    public WorkOrderStatus? FromStatus { get; private set; }
    public WorkOrderStatus ToStatus { get; private set; }
    public Guid ChangedByUserId { get; private set; }
    public User ChangedByUser { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    internal static WorkOrderStatusHistory Create(Guid workOrderId, WorkOrderStatus? fromStatus, WorkOrderStatus toStatus, Guid userId) =>
        new(workOrderId, fromStatus, toStatus, userId);
}
