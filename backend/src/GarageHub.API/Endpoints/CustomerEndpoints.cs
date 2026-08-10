using GarageHub.Application.Customers;
using GarageHub.Contracts.Customers;

namespace GarageHub.API.Endpoints;

internal static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/customers").WithTags("Customers");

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
                cancellationToken)));

        group.MapGet("/{id:guid}", async (
            Guid id,
            ICustomerService service,
            CancellationToken cancellationToken) =>
            Results.Ok(await service.GetByIdAsync(id, cancellationToken)));

        group.MapPost("/", async (
            CreateCustomerRequest request,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/customers/{id}", new CreatedCustomerResponse(id));
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateCustomerRequest request,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return Results.NoContent();
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ICustomerService service,
            CancellationToken cancellationToken) =>
        {
            await service.ArchiveAsync(id, cancellationToken);
            return Results.NoContent();
        });

        return endpoints;
    }
}
