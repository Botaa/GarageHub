using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.Application.Chat;
using GarageHub.Contracts.Chat;

namespace GarageHub.API.Endpoints;

internal static class ChatEndpoints
{
    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/chat").WithTags("Chat").RequireAuthorization();

        group.MapGet("/messages", async (int? take, IChatService service, CancellationToken token) =>
            Results.Ok(await service.GetRecentAsync(take ?? 50, token)));

        group.MapPost("/messages", async (SendChatMessageRequest request, ClaimsPrincipal principal,
            IChatService service, CancellationToken token) =>
        {
            var message = await service.SendAsync(request, GetUserId(principal), token);
            return Results.Created($"/api/chat/messages/{message.Id}", message);
        });

        return endpoints;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out var userId)
            ? userId
            : throw new InvalidOperationException("Authenticated user identifier is missing.");
    }
}
