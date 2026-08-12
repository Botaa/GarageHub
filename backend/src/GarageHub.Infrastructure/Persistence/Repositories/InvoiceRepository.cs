using GarageHub.Application.Invoices;
using GarageHub.Domain.Invoices;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class InvoiceRepository(GarageHubDbContext dbContext) : IInvoiceRepository
{
    public async Task<(IReadOnlyList<Invoice> Items, int TotalCount)> GetPageAsync(int page, int pageSize,
        InvoiceStatus? status, string? search, CancellationToken cancellationToken)
    {
        IQueryable<Invoice> query = DetailsQuery().AsNoTracking();
        if (status.HasValue) query = query.Where(invoice => invoice.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(invoice => EF.Functions.ILike(invoice.InvoiceNumber, $"%{term}%") ||
                EF.Functions.ILike(invoice.WorkOrder.WorkOrderNumber, $"%{term}%") ||
                EF.Functions.ILike(invoice.Customer.FirstName, $"%{term}%") ||
                EF.Functions.ILike(invoice.Customer.LastName, $"%{term}%") ||
                EF.Functions.ILike(invoice.WorkOrder.Vehicle.LicensePlate, $"%{term}%"));
        }
        var count = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(invoice => invoice.CreatedAt).Skip((page - 1) * pageSize)
            .Take(pageSize).ToListAsync(cancellationToken);
        return (items, count);
    }

    public Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        DetailsQuery().SingleOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);

    public Task<bool> ExistsForWorkOrderAsync(Guid workOrderId, CancellationToken cancellationToken) =>
        dbContext.Invoices.AnyAsync(invoice => invoice.WorkOrderId == workOrderId, cancellationToken);

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken) => await dbContext.Invoices.AddAsync(invoice, cancellationToken);
    public async Task SaveChangesAsync(CancellationToken cancellationToken) => await dbContext.SaveChangesAsync(cancellationToken);

    private IQueryable<Invoice> DetailsQuery() => dbContext.Invoices
        .Include(invoice => invoice.Customer)
        .Include(invoice => invoice.WorkOrder).ThenInclude(workOrder => workOrder.Vehicle)
        .Include(invoice => invoice.Items);
}
