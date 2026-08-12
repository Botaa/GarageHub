using GarageHub.Contracts.Common;
using GarageHub.Contracts.Invoices;

namespace GarageHub.Application.Invoices;

public interface IInvoiceService
{
    Task<PagedResponse<InvoiceResponse>> GetPageAsync(int page, int pageSize, string? status, string? search, CancellationToken cancellationToken);
    Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> GenerateAsync(Guid workOrderId, GenerateInvoiceRequest request, Guid userId, CancellationToken cancellationToken);
    Task ChangeStatusAsync(Guid id, ChangeInvoiceStatusRequest request, CancellationToken cancellationToken);
}
