using GarageHub.Domain.Notifications;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.WorkOrders;

public interface IWorkOrderRepository
{
    Task<(IReadOnlyList<WorkOrder> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, WorkOrderStatus? status, Guid? mechanicId,
        string? search, CancellationToken cancellationToken);
    Task<WorkOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsForAppointmentAsync(Guid appointmentId, CancellationToken cancellationToken);
    Task AddAsync(WorkOrder workOrder, CancellationToken cancellationToken);
    Task AddStatusHistoryAsync(WorkOrderStatusHistory history, CancellationToken cancellationToken);
    Task AddWorkOrderItemAsync(WorkOrderItem item, CancellationToken cancellationToken);
    Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
