using GarageHub.Application.Dashboard;
using GarageHub.Domain.Appointments;
using GarageHub.Domain.Invoices;
using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class DashboardRepository(GarageHubDbContext dbContext) : IDashboardRepository
{
    public async Task<DashboardSnapshot> GetAsync(
        Guid? mechanicId,
        bool includeSchedule,
        bool includeFinancials,
        DateTime nowUtc,
        DateTime todayStartUtc,
        DateTime tomorrowStartUtc,
        DateTime monthStartUtc,
        CancellationToken cancellationToken)
    {
        var workOrders = dbContext.WorkOrders.AsNoTracking().AsQueryable();
        if (mechanicId.HasValue)
            workOrders = workOrders.Where(workOrder => workOrder.AssignedMechanicId == mechanicId.Value);

        var activeWorkOrders = workOrders.Where(workOrder =>
            workOrder.Status != WorkOrderStatus.Closed && workOrder.Status != WorkOrderStatus.Cancelled);
        var activeCount = await activeWorkOrders.CountAsync(cancellationToken);
        var readyCount = await activeWorkOrders.CountAsync(
            workOrder => workOrder.Status == WorkOrderStatus.ReadyForPickup, cancellationToken);
        var lowStockCount = await dbContext.InventoryItems.AsNoTracking()
            .CountAsync(item => item.QuantityOnHand <= item.MinimumQuantity, cancellationToken);

        var statusRows = await workOrders.GroupBy(workOrder => workOrder.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .OrderBy(row => row.Status)
            .ToArrayAsync(cancellationToken);

        var recentWorkOrders = await activeWorkOrders
            .OrderByDescending(workOrder => workOrder.UpdatedAt ?? workOrder.CreatedAt)
            .Take(6)
            .Select(workOrder => new DashboardWorkOrderSnapshot(
                workOrder.Id,
                workOrder.WorkOrderNumber,
                workOrder.Customer.LastName + " " + workOrder.Customer.FirstName,
                workOrder.Vehicle.LicensePlate,
                workOrder.Vehicle.Make + " " + workOrder.Vehicle.Model,
                workOrder.ReportedIssue,
                workOrder.Status,
                workOrder.AssignedMechanic == null
                    ? null
                    : workOrder.AssignedMechanic.LastName + " " + workOrder.AssignedMechanic.FirstName,
                workOrder.CreatedAt))
            .ToArrayAsync(cancellationToken);

        var todayAppointments = 0;
        IReadOnlyList<DashboardAppointmentSnapshot> schedule = [];
        if (includeSchedule)
        {
            var appointments = dbContext.Appointments.AsNoTracking().Where(appointment =>
                appointment.ScheduledStart >= todayStartUtc
                && appointment.ScheduledStart < tomorrowStartUtc
                && appointment.Status != AppointmentStatus.Cancelled);
            todayAppointments = await appointments.CountAsync(cancellationToken);
            schedule = await appointments.OrderBy(appointment => appointment.ScheduledStart)
                .Take(8)
                .Select(appointment => new DashboardAppointmentSnapshot(
                    appointment.Id,
                    appointment.Customer.LastName + " " + appointment.Customer.FirstName,
                    appointment.Vehicle.LicensePlate,
                    appointment.Vehicle.Make + " " + appointment.Vehicle.Model,
                    appointment.ScheduledStart,
                    appointment.EstimatedDurationMinutes,
                    appointment.ProblemDescription,
                    appointment.Status))
                .ToArrayAsync(cancellationToken);
        }

        decimal? monthlyRevenue = null;
        IReadOnlyList<DashboardMechanicSnapshot> mechanicWorkload = [];
        if (includeFinancials)
        {
            monthlyRevenue = await dbContext.Invoices.AsNoTracking()
                .Where(invoice => invoice.Status == InvoiceStatus.Paid && invoice.PaidAt >= monthStartUtc && invoice.PaidAt <= nowUtc)
                .SumAsync(invoice => (decimal?)invoice.GrossAmount, cancellationToken) ?? 0;
            var workloadRows = await dbContext.WorkOrders.AsNoTracking()
                .Where(workOrder => workOrder.AssignedMechanicId != null
                    && workOrder.Status != WorkOrderStatus.Closed
                    && workOrder.Status != WorkOrderStatus.Cancelled)
                .GroupBy(workOrder => new
                {
                    Id = workOrder.AssignedMechanicId!.Value,
                    workOrder.AssignedMechanic!.FirstName,
                    workOrder.AssignedMechanic.LastName,
                })
                .Select(group => new
                {
                    MechanicId = group.Key.Id,
                    MechanicName = group.Key.LastName + " " + group.Key.FirstName,
                    ActiveWorkOrders = group.Count(),
                })
                .ToArrayAsync(cancellationToken);
            mechanicWorkload = workloadRows
                .OrderByDescending(item => item.ActiveWorkOrders)
                .Select(item => new DashboardMechanicSnapshot(
                    item.MechanicId, item.MechanicName, item.ActiveWorkOrders))
                .ToArray();
        }

        return new DashboardSnapshot(
            todayAppointments,
            activeCount,
            readyCount,
            lowStockCount,
            monthlyRevenue,
            statusRows.Select(row => (row.Status, row.Count)).ToArray(),
            recentWorkOrders,
            schedule,
            mechanicWorkload);
    }
}
