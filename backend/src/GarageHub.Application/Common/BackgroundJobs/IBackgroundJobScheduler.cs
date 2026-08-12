namespace GarageHub.Application.Common.BackgroundJobs;

public interface IBackgroundJobScheduler
{
    Task EnqueueNotificationDeliveryAsync(Guid notificationId, CancellationToken cancellationToken);
}
