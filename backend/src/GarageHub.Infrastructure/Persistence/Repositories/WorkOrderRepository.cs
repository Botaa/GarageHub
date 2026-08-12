using GarageHub.Application.WorkOrders;
using GarageHub.Domain.Notifications;
using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class WorkOrderRepository(GarageHubDbContext dbContext) : IWorkOrderRepository
{
    public async Task<(IReadOnlyList<WorkOrder> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, WorkOrderStatus? status, Guid? mechanicId,
        string? search, CancellationToken cancellationToken)
    {
        IQueryable<WorkOrder> query = DetailsQuery().AsNoTracking();
        if (status.HasValue) query = query.Where(workOrder => workOrder.Status == status.Value);
        if (mechanicId.HasValue) query = query.Where(workOrder => workOrder.AssignedMechanicId == mechanicId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(workOrder =>
                EF.Functions.ILike(workOrder.WorkOrderNumber, $"%{term}%") ||
                EF.Functions.ILike(workOrder.Vehicle.LicensePlate, $"%{term}%") ||
                EF.Functions.ILike(workOrder.Customer.FirstName, $"%{term}%") ||
                EF.Functions.ILike(workOrder.Customer.LastName, $"%{term}%"));
        }

        var count = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(workOrder => workOrder.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, count);
    }

    public Task<WorkOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        DetailsQuery().SingleOrDefaultAsync(workOrder => workOrder.Id == id, cancellationToken);

    public Task<bool> ExistsForAppointmentAsync(Guid appointmentId, CancellationToken cancellationToken) =>
        dbContext.WorkOrders.AnyAsync(workOrder => workOrder.AppointmentId == appointmentId, cancellationToken);

    public async Task AddAsync(WorkOrder workOrder, CancellationToken cancellationToken) =>
        await dbContext.WorkOrders.AddAsync(workOrder, cancellationToken);

    public async Task AddStatusHistoryAsync(WorkOrderStatusHistory history, CancellationToken cancellationToken) =>
        await dbContext.WorkOrderStatusHistory.AddAsync(history, cancellationToken);

    public async Task AddWorkOrderItemAsync(WorkOrderItem item, CancellationToken cancellationToken) =>
        await dbContext.WorkOrderItems.AddAsync(item, cancellationToken);

    public async Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken) =>
        await dbContext.Notifications.AddAsync(notification, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken) =>
        await dbContext.SaveChangesAsync(cancellationToken);

    private IQueryable<WorkOrder> DetailsQuery() => dbContext.WorkOrders
        .Include(workOrder => workOrder.Customer)
        .Include(workOrder => workOrder.Vehicle)
        .Include(workOrder => workOrder.AssignedMechanic)
        .Include(workOrder => workOrder.StatusHistory)
            .ThenInclude(history => history.ChangedByUser)
        .Include(workOrder => workOrder.Items);
}
