using GarageHub.Domain.Appointments;
using GarageHub.Domain.Invoices;
using GarageHub.Domain.WorkOrders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GarageHub.Infrastructure.BackgroundJobs;

public sealed class DailyReportJob(
    Persistence.GarageHubDbContext dbContext,
    ILogger<DailyReportJob> logger)
{
    public async Task ExecuteAsync()
    {
        var now = DateTime.UtcNow;
        var since = now.AddDays(-1);
        var activeWorkOrders = await dbContext.WorkOrders.AsNoTracking().CountAsync(workOrder =>
            workOrder.Status != WorkOrderStatus.Closed && workOrder.Status != WorkOrderStatus.Cancelled);
        var createdWorkOrders = await dbContext.WorkOrders.AsNoTracking()
            .CountAsync(workOrder => workOrder.CreatedAt >= since);
        var appointments = await dbContext.Appointments.AsNoTracking()
            .CountAsync(appointment => appointment.CreatedAt >= since && appointment.Status != AppointmentStatus.Cancelled);
        var paidRevenue = await dbContext.Invoices.AsNoTracking()
            .Where(invoice => invoice.Status == InvoiceStatus.Paid && invoice.PaidAt >= since)
            .SumAsync(invoice => (decimal?)invoice.GrossAmount) ?? 0;

        logger.LogInformation(
            "DAILY REPORT: {ActiveWorkOrders} active work orders, {CreatedWorkOrders} opened, {Appointments} appointments created and {PaidRevenue} HUF paid revenue in the last 24 hours.",
            activeWorkOrders,
            createdWorkOrders,
            appointments,
            paidRevenue);
    }
}
