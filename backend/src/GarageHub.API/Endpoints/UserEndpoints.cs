using GarageHub.API.Auth;
using GarageHub.Application.Users;
using GarageHub.Contracts.Users;

namespace GarageHub.API.Endpoints;

internal static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapGet("/", async (
            IUserService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetAllAsync(cancellationToken)));

        group.MapPost("/", async (
            CreateUserRequest request,
            IUserService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/users/{id}", new CreatedUserResponse(id));
        });

        return endpoints;
    }
}
