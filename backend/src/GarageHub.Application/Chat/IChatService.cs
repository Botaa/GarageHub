using GarageHub.Contracts.Chat;

namespace GarageHub.Application.Chat;

public interface IChatService
{
    Task<IReadOnlyList<ChatMessageResponse>> GetRecentAsync(int take, CancellationToken cancellationToken);
    Task<ChatMessageResponse> SendAsync(SendChatMessageRequest request, Guid senderUserId, CancellationToken cancellationToken);
}
