using GarageHub.Application.Vehicles;
using GarageHub.Contracts.Vehicles;
using GarageHub.API.Auth;

namespace GarageHub.API.Endpoints;

internal static class VehicleEndpoints
{
    public static IEndpointRouteBuilder MapVehicleEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/vehicles")
            .WithTags("Vehicles");

        group.MapGet("/", async (
            int? page,
            int? pageSize,
            string? search,
            Guid? customerId,
            IVehicleService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetPageAsync(
                page ?? 1,
                pageSize ?? 20,
                search,
                customerId,
                cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.VehicleRead);

        group.MapGet("/{id:guid}", async (
            Guid id,
            IVehicleService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetByIdAsync(id, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.VehicleRead);

        group.MapPost("/", async (
            CreateVehicleRequest request,
            IVehicleService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/vehicles/{id}", new CreatedVehicleResponse(id));
        }).RequireAuthorization(AuthorizationPolicies.VehicleWrite);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateVehicleRequest request,
            IVehicleService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.VehicleWrite);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IVehicleService service,
            CancellationToken cancellationToken) =>
        {
            await service.ArchiveAsync(id, cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.VehicleWrite);

        endpoints.MapGet("/api/customers/{customerId:guid}/vehicles", async (
            Guid customerId,
            int? page,
            int? pageSize,
            IVehicleService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetPageAsync(
                page ?? 1,
                pageSize ?? 100,
                null,
                customerId,
                cancellationToken)))
            .WithTags("Vehicles")
            .RequireAuthorization(AuthorizationPolicies.VehicleRead);

        return endpoints;
    }
}
