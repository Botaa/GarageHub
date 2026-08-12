using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GarageHub.Infrastructure.BackgroundJobs;

public sealed class NotificationDeliveryJob(
    Persistence.GarageHubDbContext dbContext,
    ILogger<NotificationDeliveryJob> logger)
{
    public async Task ExecuteAsync(Guid notificationId)
    {
        var notification = await dbContext.Notifications.AsNoTracking()
            .Include(item => item.Customer)
            .Include(item => item.WorkOrder)
            .SingleOrDefaultAsync(item => item.Id == notificationId);
        if (notification is null)
        {
            logger.LogWarning("Notification {NotificationId} no longer exists; delivery was skipped.", notificationId);
            return;
        }

        if (string.IsNullOrWhiteSpace(notification.Customer.Email))
        {
            logger.LogInformation(
                "EMAIL MOCK skipped for notification {NotificationId}: customer {CustomerId} has no email address.",
                notification.Id,
                notification.CustomerId);
            return;
        }

        logger.LogInformation(
            "EMAIL MOCK delivered to {Email}. Subject: {Title}. Work order: {WorkOrderNumber}. Message: {Message}",
            notification.Customer.Email,
            notification.Title,
            notification.WorkOrder.WorkOrderNumber,
            notification.Message);
    }
}
