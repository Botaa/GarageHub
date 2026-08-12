using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.API.Auth;
using GarageHub.Application.Appointments;
using GarageHub.Contracts.Appointments;

namespace GarageHub.API.Endpoints;

internal static class AppointmentEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/appointments")
            .WithTags("Appointments")
            .RequireAuthorization(AuthorizationPolicies.AppointmentAccess);

        group.MapGet("/", async (
            int? page,
            int? pageSize,
            DateTime? from,
            DateTime? until,
            string? status,
            Guid? customerId,
            Guid? vehicleId,
            IAppointmentService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetPageAsync(
                page ?? 1, pageSize ?? 50, from, until, status,
                customerId, vehicleId, cancellationToken)));

        group.MapGet("/{id:guid}", async (
            Guid id,
            IAppointmentService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetByIdAsync(id, cancellationToken)));

        group.MapPost("/", async (
            CreateAppointmentRequest request,
            ClaimsPrincipal principal,
            IAppointmentService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.CreateAsync(
                request, GetUserId(principal), cancellationToken);
            return Results.Created($"/api/appointments/{id}", new CreatedAppointmentResponse(id));
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateAppointmentRequest request,
            IAppointmentService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return Results.NoContent();
        });

        group.MapPatch("/{id:guid}/status", async (
            Guid id,
            ChangeAppointmentStatusRequest request,
            IAppointmentService service,
            CancellationToken cancellationToken) =>
        {
            await service.ChangeStatusAsync(id, request, cancellationToken);
            return Results.NoContent();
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
