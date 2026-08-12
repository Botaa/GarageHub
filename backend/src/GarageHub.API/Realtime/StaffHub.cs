using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.Application.Chat;
using GarageHub.Contracts.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GarageHub.API.Realtime;

[Authorize]
public sealed class StaffHub(IChatService chatService) : Hub<IStaffClient>
{
    public Task<ChatMessageResponse> SendMessage(SendChatMessageRequest request) =>
        chatService.SendAsync(request, GetUserId(), Context.ConnectionAborted);

    private Guid GetUserId()
    {
        var value = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Context.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out var userId)
            ? userId
            : throw new HubException("Authenticated user identifier is missing.");
    }
}
