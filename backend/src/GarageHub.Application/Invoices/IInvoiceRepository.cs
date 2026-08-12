using GarageHub.Domain.Invoices;

namespace GarageHub.Application.Invoices;

public interface IInvoiceRepository
{
    Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(int page, int pageSize, InvoiceStatus? status, string? search, CancellationToken cancellationToken);
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsForWorkOrderAsync(Guid workOrderId, CancellationToken cancellationToken);
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
