using GarageHub.Application.Customers;
using GarageHub.Contracts.Customers;
using GarageHub.API.Auth;

namespace GarageHub.API.Endpoints;

internal static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/customers")
            .WithTags("Customers");

        group.MapGet("/", async (
            int? page,
            int? pageSize,
            string? search,
            ICustomerService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetPageAsync(
                page ?? 1,
                pageSize ?? 20,
                search,
                cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.CustomerAccess);

        group.MapGet("/{id:guid}", async (
            Guid id,
            ICustomerService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetByIdAsync(id, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.CustomerAccess);

        group.MapPost("/", async (
            CreateCustomerRequest request,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/customers/{id}", new CreatedCustomerResponse(id));
        }).RequireAuthorization(AuthorizationPolicies.CustomerAccess);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateCustomerRequest request,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.CustomerAccess);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            await service.ArchiveAsync(id, cancellationToken);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.CustomerAccess);

        return endpoints;
    }
}
