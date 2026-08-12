using GarageHub.Domain.Chat;

namespace GarageHub.Domain.Tests;

public sealed class ChatMessageTests
{
    [Fact]
    public void Create_normalizes_message_and_sets_timestamp()
    {
        var before = DateTime.UtcNow;

        var message = ChatMessage.Create(Guid.NewGuid(), "  Sziasztok!  ");

        Assert.Equal("Sziasztok!", message.Content);
        Assert.True(message.CreatedAt >= before);
    }

    [Fact]
    public void Create_rejects_empty_message() =>
        Assert.Throws<ArgumentException>(() => ChatMessage.Create(Guid.NewGuid(), "   "));

    [Fact]
    public void Create_rejects_message_over_limit() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ChatMessage.Create(Guid.NewGuid(), new string('a', 1001)));

    [Fact]
    public void Create_rejects_missing_sender() =>
        Assert.Throws<ArgumentException>(() => ChatMessage.Create(Guid.Empty, "Hello"));
}
