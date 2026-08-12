using GarageHub.Contracts.Chat;
using GarageHub.Contracts.Realtime;

namespace GarageHub.Application.Common.Realtime;

public interface IRealtimeNotifier
{
    Task ChatMessageCreatedAsync(ChatMessageResponse message, CancellationToken cancellationToken);
    Task WorkOrderChangedAsync(WorkOrderChangedEvent change, CancellationToken cancellationToken);
    Task NotificationCreatedAsync(RealtimeNotificationEvent notification, CancellationToken cancellationToken);
}
