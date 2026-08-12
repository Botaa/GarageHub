namespace GarageHub.Contracts.Realtime;

public sealed record WorkOrderChangedEvent(Guid WorkOrderId, string ChangeType, string Status);

public sealed record RealtimeNotificationEvent(
    Guid WorkOrderId,
    string Title,
    string Message,
    DateTime CreatedAt);
