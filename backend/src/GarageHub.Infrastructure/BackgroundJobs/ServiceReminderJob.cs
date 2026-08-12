using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GarageHub.Infrastructure.BackgroundJobs;

public sealed class ServiceReminderJob(
    Persistence.GarageHubDbContext dbContext,
    ILogger<ServiceReminderJob> logger)
{
    public async Task ExecuteAsync()
    {
        var cutoff = DateTime.UtcNow.AddMonths(-11);
        var reminders = await dbContext.WorkOrders.AsNoTracking()
            .Where(workOrder => workOrder.Customer.Email != null)
            .GroupBy(workOrder => new
            {
                workOrder.VehicleId,
                workOrder.Vehicle.LicensePlate,
                workOrder.CustomerId,
                workOrder.Customer.Email,
                workOrder.Customer.FirstName,
                workOrder.Customer.LastName,
            })
            .Select(group => new
            {
                group.Key,
                LastServiceAt = group.Max(workOrder => workOrder.ClosedAt ?? workOrder.CreatedAt),
            })
            .Where(item => item.LastServiceAt <= cutoff)
            .OrderBy(item => item.LastServiceAt)
            .Take(100)
            .ToArrayAsync();

        foreach (var reminder in reminders)
        {
            logger.LogInformation(
                "SERVICE REMINDER MOCK for {CustomerName} ({Email}), vehicle {LicensePlate}; last service: {LastServiceAt}.",
                reminder.Key.LastName + " " + reminder.Key.FirstName,
                reminder.Key.Email,
                reminder.Key.LicensePlate,
                reminder.LastServiceAt);
        }

        logger.LogInformation("SERVICE REMINDER REPORT: {ReminderCount} reminder candidates found.", reminders.Length);
    }
}
