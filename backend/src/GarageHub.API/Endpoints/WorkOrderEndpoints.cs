using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.API.Auth;
using GarageHub.Application.WorkOrders;
using GarageHub.Contracts.WorkOrders;

namespace GarageHub.API.Endpoints;

internal static class WorkOrderEndpoints
{
    public static IEndpointRouteBuilder MapWorkOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/work-orders")
            .WithTags("Work orders")
            .RequireAuthorization(AuthorizationPolicies.WorkOrderAccess);

        group.MapGet("/", async (int? page, int? pageSize, string? status, Guid? mechanicId, string? search,
            ClaimsPrincipal principal, IWorkOrderService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetPageAsync(page ?? 1, pageSize ?? 50, status, mechanicId, search,
                GetUserId(principal), IsMechanic(principal), cancellationToken)));

        group.MapGet("/mechanics", async (IWorkOrderService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetMechanicsAsync(cancellationToken)));

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IWorkOrderService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.GetByIdAsync(id, GetUserId(principal), IsMechanic(principal), cancellationToken)));

        group.MapPost("/", async (CreateWorkOrderRequest request, ClaimsPrincipal principal,
            IWorkOrderService service, CancellationToken cancellationToken) =>
        {
            var id = await service.CreateFromAppointmentAsync(request, GetUserId(principal), cancellationToken);
            return Results.Created($"/api/work-orders/{id}", new CreatedWorkOrderResponse(id));
        }).RequireAuthorization(AuthorizationPolicies.WorkOrderCreate);

        group.MapPut("/{id:guid}", async (Guid id, UpdateWorkOrderRequest request, ClaimsPrincipal principal,
            IWorkOrderService service, CancellationToken cancellationToken) =>
        {
            await service.UpdateAsync(id, request, GetUserId(principal), IsMechanic(principal), cancellationToken);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/status", async (Guid id, ChangeWorkOrderStatusRequest request,
            ClaimsPrincipal principal, IWorkOrderService service, CancellationToken cancellationToken) =>
        {
            await service.ChangeStatusAsync(id, request, GetUserId(principal), IsMechanic(principal), cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.WorkOrderStatus);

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

    private static bool IsMechanic(ClaimsPrincipal principal) => principal.IsInRole("Mechanic");
}
