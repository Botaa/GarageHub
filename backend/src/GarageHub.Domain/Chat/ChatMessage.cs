using GarageHub.Domain.Common;
using GarageHub.Domain.Users;

namespace GarageHub.Domain.Chat;

public sealed class ChatMessage : Entity
{
    private ChatMessage() { }

    private ChatMessage(Guid senderUserId, string content)
    {
        if (senderUserId == Guid.Empty) throw new ArgumentException("Sender is required.", nameof(senderUserId));
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        var normalized = content.Trim();
        if (normalized.Length > 1000) throw new ArgumentOutOfRangeException(nameof(content), "A chat message can contain at most 1000 characters.");

        SenderUserId = senderUserId;
        Content = normalized;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid SenderUserId { get; private set; }
    public User SenderUser { get; private set; } = null!;
    public string Content { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public static ChatMessage Create(Guid senderUserId, string content) => new(senderUserId, content);
}
