using GarageHub.Contracts.Chat;
using GarageHub.Contracts.Realtime;

namespace GarageHub.API.Realtime;

public interface IStaffClient
{
    Task ChatMessageReceived(ChatMessageResponse message);
    Task WorkOrderChanged(WorkOrderChangedEvent change);
    Task NotificationReceived(RealtimeNotificationEvent notification);
}
