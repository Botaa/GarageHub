using GarageHub.Application.Common.Realtime;
using GarageHub.Contracts.Chat;
using GarageHub.Contracts.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace GarageHub.API.Realtime;

internal sealed class SignalRRealtimeNotifier(
    IHubContext<StaffHub, IStaffClient> hubContext,
    ILogger<SignalRRealtimeNotifier> logger) : IRealtimeNotifier
{
    public Task ChatMessageCreatedAsync(ChatMessageResponse message, CancellationToken cancellationToken) =>
        SendSafelyAsync(() => hubContext.Clients.All.ChatMessageReceived(message), "chat message");

    public Task WorkOrderChangedAsync(WorkOrderChangedEvent change, CancellationToken cancellationToken) =>
        SendSafelyAsync(() => hubContext.Clients.All.WorkOrderChanged(change), "work-order update");

    public Task NotificationCreatedAsync(RealtimeNotificationEvent notification, CancellationToken cancellationToken) =>
        SendSafelyAsync(() => hubContext.Clients.All.NotificationReceived(notification), "notification");

    private async Task SendSafelyAsync(Func<Task> send, string eventName)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not broadcast realtime {EventName}.", eventName);
        }
    }
}
