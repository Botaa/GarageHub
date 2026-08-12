using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.API.Auth;
using GarageHub.Application.Inventory;
using GarageHub.Contracts.Inventory;

namespace GarageHub.API.Endpoints;

internal static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var items = endpoints.MapGroup("/api/inventory-items").WithTags("Inventory")
            .RequireAuthorization(AuthorizationPolicies.InventoryRead);
        items.MapGet("/", async (int? page, int? pageSize, string? search, bool? lowStockOnly, Guid? supplierId,
            IInventoryService service, CancellationToken token) => Results.Ok(await service.GetPageAsync(
                page ?? 1, pageSize ?? 50, search, lowStockOnly ?? false, supplierId, token)));
        items.MapGet("/low-stock", async (IInventoryService service, CancellationToken token) =>
            Results.Ok(await service.GetPageAsync(1, 100, null, true, null, token)));
        items.MapGet("/{id:guid}", async (Guid id, IInventoryService service, CancellationToken token) =>
            Results.Ok(await service.GetByIdAsync(id, token)));
        items.MapGet("/{id:guid}/stock-movements", async (Guid id, IInventoryService service, CancellationToken token) =>
            Results.Ok(await service.GetMovementsAsync(id, token)));
        items.MapPost("/", async (CreateInventoryItemRequest request, ClaimsPrincipal principal,
            IInventoryService service, CancellationToken token) =>
        {
            var id = await service.CreateAsync(request, GetUserId(principal), token);
            return Results.Created($"/api/inventory-items/{id}", new CreatedInventoryItemResponse(id));
        }).RequireAuthorization(AuthorizationPolicies.InventoryManage);
        items.MapPut("/{id:guid}", async (Guid id, UpdateInventoryItemRequest request,
            IInventoryService service, CancellationToken token) =>
        {
            await service.UpdateAsync(id, request, token);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.InventoryManage);
        items.MapPost("/{id:guid}/stock-movements", async (Guid id, CreateStockMovementRequest request,
            ClaimsPrincipal principal, IInventoryService service, CancellationToken token) =>
        {
            await service.AddMovementAsync(id, request, GetUserId(principal), token);
            return Results.NoContent();
        }).RequireAuthorization(AuthorizationPolicies.InventoryManage);

        var suppliers = endpoints.MapGroup("/api/suppliers").WithTags("Suppliers")
            .RequireAuthorization(AuthorizationPolicies.InventoryRead);
        suppliers.MapGet("/", async (IInventoryService service, CancellationToken token) =>
            Results.Ok(await service.GetSuppliersAsync(token)));
        suppliers.MapPost("/", async (CreateSupplierRequest request, IInventoryService service, CancellationToken token) =>
        {
            var id = await service.CreateSupplierAsync(request, token);
            return Results.Created($"/api/suppliers/{id}", new CreatedSupplierResponse(id));
        }).RequireAuthorization(AuthorizationPolicies.InventoryManage);

        endpoints.MapPost("/api/work-orders/{workOrderId:guid}/items", async (Guid workOrderId,
            UseInventoryItemRequest request, ClaimsPrincipal principal, IInventoryService service, CancellationToken token) =>
        {
            await service.UseOnWorkOrderAsync(workOrderId, request, GetUserId(principal), principal.IsInRole("Mechanic"), token);
            return Results.NoContent();
        }).WithTags("Work orders").RequireAuthorization(AuthorizationPolicies.InventoryUsage);

        return endpoints;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out var id) ? id : throw new InvalidOperationException("Authenticated user identifier is missing.");
    }
}
