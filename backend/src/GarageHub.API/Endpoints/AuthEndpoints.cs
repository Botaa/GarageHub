using GarageHub.Application.Auth;
using GarageHub.Contracts.Auth;

namespace GarageHub.API.Endpoints;

internal static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/login", async (
            LoginRequest request,
            IAuthService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.LoginAsync(request, cancellationToken)));

        group.MapPost("/refresh", async (
            RefreshTokenRequest request,
            IAuthService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.RefreshAsync(request, cancellationToken)));

        group.MapPost("/logout", async (
            LogoutRequest request,
            IAuthService service,
            CancellationToken cancellationToken) =>
        {
            await service.LogoutAsync(request, cancellationToken);
            return Results.NoContent();
        });

        return endpoints;
    }
}
