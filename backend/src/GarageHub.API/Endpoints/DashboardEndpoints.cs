using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.Application.Dashboard;

namespace GarageHub.API.Endpoints;

internal static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/dashboard", async (ClaimsPrincipal principal, IDashboardService service, CancellationToken token) =>
            Results.Ok(await service.GetAsync(GetUserId(principal), GetRole(principal), token)))
            .WithTags("Dashboard")
            .RequireAuthorization();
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

    private static string GetRole(ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.Role)
        ?? throw new InvalidOperationException("Authenticated user role is missing.");
}
