using FluentValidation;
using GarageHub.Application.Auth;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.Common.Realtime;
using GarageHub.Contracts.Chat;
using GarageHub.Domain.Chat;

namespace GarageHub.Application.Chat;

internal sealed class ChatService(
    IChatRepository repository,
    IUserRepository userRepository,
    IRealtimeNotifier realtimeNotifier,
    IValidator<SendChatMessageRequest> validator) : IChatService
{
    public async Task<IReadOnlyList<ChatMessageResponse>> GetRecentAsync(int take, CancellationToken cancellationToken) =>
        (await repository.GetRecentAsync(Math.Clamp(take, 1, 100), cancellationToken)).Select(Map).ToArray();

    public async Task<ChatMessageResponse> SendAsync(
        SendChatMessageRequest request,
        Guid senderUserId,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid) throw new RequestValidationException(validation.Errors);

        var sender = await userRepository.GetByIdAsync(senderUserId, cancellationToken)
            ?? throw new NotFoundException($"User '{senderUserId}' was not found.");
        if (!sender.IsActive) throw new ConflictException("Inactive users cannot send chat messages.");

        var message = ChatMessage.Create(senderUserId, request.Content);
        await repository.AddAsync(message, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        var response = new ChatMessageResponse(
            message.Id,
            sender.Id,
            $"{sender.FirstName} {sender.LastName}",
            sender.Role.ToString(),
            message.Content,
            message.CreatedAt);
        await realtimeNotifier.ChatMessageCreatedAsync(response, cancellationToken);
        return response;
    }

    private static ChatMessageResponse Map(ChatMessage message) => new(
        message.Id,
        message.SenderUserId,
        $"{message.SenderUser.FirstName} {message.SenderUser.LastName}",
        message.SenderUser.Role.ToString(),
        message.Content,
        message.CreatedAt);
}
