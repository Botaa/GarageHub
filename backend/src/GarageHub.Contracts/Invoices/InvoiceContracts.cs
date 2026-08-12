namespace GarageHub.Contracts.Invoices;

public sealed record GenerateInvoiceRequest(decimal VatRate);
public sealed record ChangeInvoiceStatusRequest(string Status);
public sealed record CreatedInvoiceResponse(Guid Id);
public sealed record InvoiceItemResponse(Guid Id, string Description, decimal Quantity, decimal UnitPrice,
    decimal NetAmount, decimal VatAmount, decimal GrossAmount);
public sealed record InvoiceResponse(Guid Id, string InvoiceNumber, Guid WorkOrderId, string WorkOrderNumber,
    Guid CustomerId, string CustomerName, string? CustomerAddress, string LicensePlate, string VehicleName,
    string Status, decimal NetAmount, decimal VatRate, decimal VatAmount, decimal GrossAmount,
    DateTime? IssuedAt, DateTime? PaidAt, DateTime CreatedAt, IReadOnlyList<InvoiceItemResponse> Items);
