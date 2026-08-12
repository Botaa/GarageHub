using GarageHub.Application.Common.BackgroundJobs;
using GarageHub.Infrastructure.BackgroundJobs;
using Hangfire;

namespace GarageHub.API.BackgroundJobs;

internal sealed class HangfireBackgroundJobScheduler(
    IBackgroundJobClient backgroundJobs,
    ILogger<HangfireBackgroundJobScheduler> logger) : IBackgroundJobScheduler
{
    public Task EnqueueNotificationDeliveryAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        try
        {
            backgroundJobs.Enqueue<NotificationDeliveryJob>(job => job.ExecuteAsync(notificationId));
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not enqueue delivery for notification {NotificationId}.", notificationId);
        }
        return Task.CompletedTask;
    }
}
