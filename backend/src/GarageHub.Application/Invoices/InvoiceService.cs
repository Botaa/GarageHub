using FluentValidation;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.WorkOrders;
using GarageHub.Contracts.Common;
using GarageHub.Contracts.Invoices;
using GarageHub.Domain.Invoices;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.Invoices;

internal sealed class InvoiceService(IInvoiceRepository repository, IWorkOrderRepository workOrderRepository,
    IValidator<GenerateInvoiceRequest> generateValidator,
    IValidator<ChangeInvoiceStatusRequest> statusValidator) : IInvoiceService
{
    public async Task<PagedResponse<InvoiceResponse>> GetPageAsync(int page, int pageSize, string? status, string? search, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        InvoiceStatus? parsed = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<InvoiceStatus>(status, true, out var value)) throw new ValidationException("The invoice status filter is invalid.");
            parsed = value;
        }
        var (items, count) = await repository.GetPageAsync(page, pageSize, parsed, search, cancellationToken);
        return new PagedResponse<InvoiceResponse>(items.Select(Map).ToArray(), page, pageSize, count, (int)Math.Ceiling(count / (double)pageSize));
    }

    public async Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Map(await GetRequiredAsync(id, cancellationToken));

    public async Task<Guid> GenerateAsync(Guid workOrderId, GenerateInvoiceRequest request, Guid userId, CancellationToken cancellationToken)
    {
        await ValidateAsync(generateValidator, request, cancellationToken);
        if (await repository.ExistsForWorkOrderAsync(workOrderId, cancellationToken))
            throw new ConflictException("An invoice already exists for this work order.");
        var workOrder = await workOrderRepository.GetByIdAsync(workOrderId, cancellationToken)
            ?? throw new NotFoundException($"Work order '{workOrderId}' was not found.");
        if (workOrder.Status == WorkOrderStatus.Cancelled) throw new ConflictException("A cancelled work order cannot be invoiced.");
        if (workOrder.TotalAmount <= 0) throw new ConflictException("A zero-value work order cannot be invoiced.");

        var number = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..19].ToUpperInvariant();
        var invoice = Invoice.Create(number, workOrder.Id, workOrder.CustomerId, request.VatRate, userId);
        if (workOrder.LaborTotal > 0) invoice.AddItem("Munkadíj", workOrder.LaborHours, workOrder.LaborRate);
        foreach (var part in workOrder.Items.OrderBy(item => item.CreatedAt))
            invoice.AddItem(part.Description, part.Quantity, part.UnitPrice);
        var itemPartsTotal = workOrder.Items.Sum(item => item.TotalPrice);
        if (workOrder.PartsTotal > itemPartsTotal)
            invoice.AddItem("Egyéb alkatrész és anyagköltség", 1, workOrder.PartsTotal - itemPartsTotal);

        await repository.AddAsync(invoice, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return invoice.Id;
    }

    public async Task ChangeStatusAsync(Guid id, ChangeInvoiceStatusRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(statusValidator, request, cancellationToken);
        var invoice = await GetRequiredAsync(id, cancellationToken);
        var next = Enum.Parse<InvoiceStatus>(request.Status, true);
        try { invoice.ChangeStatus(next); }
        catch (InvalidOperationException exception) { throw new ConflictException(exception.Message); }
        await repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Invoice> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"Invoice '{id}' was not found.");

    private static async Task ValidateAsync<T>(IValidator<T> validator, T model, CancellationToken token)
    {
        var result = await validator.ValidateAsync(model, token);
        if (!result.IsValid) throw new RequestValidationException(result.Errors);
    }

    private static InvoiceResponse Map(Invoice invoice)
    {
        var address = string.Join(", ", new[] { invoice.Customer.PostalCode, invoice.Customer.City, invoice.Customer.AddressLine }.Where(value => !string.IsNullOrWhiteSpace(value)));
        return new InvoiceResponse(invoice.Id, invoice.InvoiceNumber, invoice.WorkOrderId, invoice.WorkOrder.WorkOrderNumber,
            invoice.CustomerId, $"{invoice.Customer.LastName} {invoice.Customer.FirstName}", string.IsNullOrWhiteSpace(address) ? null : address,
            invoice.WorkOrder.Vehicle.LicensePlate, $"{invoice.WorkOrder.Vehicle.Make} {invoice.WorkOrder.Vehicle.Model}",
            invoice.Status.ToString(), invoice.NetAmount, invoice.VatRate, invoice.VatAmount, invoice.GrossAmount,
            invoice.IssuedAt, invoice.PaidAt, invoice.CreatedAt, invoice.Items.Select(item => new InvoiceItemResponse(item.Id,
                item.Description, item.Quantity, item.UnitPrice, item.NetAmount, item.VatAmount, item.GrossAmount)).ToArray());
    }
}
