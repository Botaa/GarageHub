using GarageHub.Application.Chat;
using GarageHub.Contracts.Chat;

namespace GarageHub.Application.Tests;

public sealed class ChatValidatorTests
{
    [Theory]
    [InlineData("Szia", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public async Task Message_content_is_validated(string content, bool expected)
    {
        var result = await new SendChatMessageRequestValidator().ValidateAsync(new SendChatMessageRequest(content));

        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public async Task Message_has_a_thousand_character_limit()
    {
        var result = await new SendChatMessageRequestValidator().ValidateAsync(
            new SendChatMessageRequest(new string('a', 1001)));

        Assert.False(result.IsValid);
    }
}
