namespace GarageHub.Contracts.Chat;

public sealed record SendChatMessageRequest(string Content);

public sealed record ChatMessageResponse(
    Guid Id,
    Guid SenderUserId,
    string SenderName,
    string SenderRole,
    string Content,
    DateTime CreatedAt);
