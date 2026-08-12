using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GarageHub.API.Auth;
using GarageHub.Application.Invoices;
using GarageHub.Contracts.Invoices;

namespace GarageHub.API.Endpoints;

internal static class InvoiceEndpoints
{
    public static IEndpointRouteBuilder MapInvoiceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var invoices = endpoints.MapGroup("/api/invoices").WithTags("Invoices")
            .RequireAuthorization(AuthorizationPolicies.InvoiceAccess);
        invoices.MapGet("/", async (int? page, int? pageSize, string? status, string? search,
            IInvoiceService service, CancellationToken token) => Results.Ok(await service.GetPageAsync(
                page ?? 1, pageSize ?? 50, status, search, token)));
        invoices.MapGet("/{id:guid}", async (Guid id, IInvoiceService service, CancellationToken token) =>
            Results.Ok(await service.GetByIdAsync(id, token)));
        invoices.MapPatch("/{id:guid}/status", async (Guid id, ChangeInvoiceStatusRequest request,
            IInvoiceService service, CancellationToken token) =>
        {
            await service.ChangeStatusAsync(id, request, token);
            return Results.NoContent();
        });

        endpoints.MapPost("/api/work-orders/{workOrderId:guid}/invoice", async (Guid workOrderId,
            GenerateInvoiceRequest request, ClaimsPrincipal principal, IInvoiceService service, CancellationToken token) =>
        {
            var id = await service.GenerateAsync(workOrderId, request, GetUserId(principal), token);
            return Results.Created($"/api/invoices/{id}", new CreatedInvoiceResponse(id));
        }).WithTags("Work orders").RequireAuthorization(AuthorizationPolicies.InvoiceAccess);
        return endpoints;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out var id) ? id : throw new InvalidOperationException("Authenticated user identifier is missing.");
    }
}
