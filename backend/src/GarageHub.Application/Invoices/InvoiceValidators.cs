using FluentValidation;
using GarageHub.Contracts.Invoices;
using GarageHub.Domain.Invoices;

namespace GarageHub.Application.Invoices;

public sealed class GenerateInvoiceRequestValidator : AbstractValidator<GenerateInvoiceRequest>
{
    public GenerateInvoiceRequestValidator() => RuleFor(request => request.VatRate).InclusiveBetween(0, 100);
}

public sealed class ChangeInvoiceStatusRequestValidator : AbstractValidator<ChangeInvoiceStatusRequest>
{
    public ChangeInvoiceStatusRequestValidator() => RuleFor(request => request.Status).NotEmpty()
        .Must(status => Enum.TryParse<InvoiceStatus>(status, true, out _)).WithMessage("The invoice status is invalid.");
}
