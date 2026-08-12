using FluentValidation;
using GarageHub.Contracts.WorkOrders;

namespace GarageHub.Application.WorkOrders;

public sealed class UpdateWorkOrderRequestValidator : AbstractValidator<UpdateWorkOrderRequest>
{
    public UpdateWorkOrderRequestValidator()
    {
        RuleFor(request => request.ReportedIssue).NotEmpty().MaximumLength(2000);
        RuleFor(request => request.Diagnosis).MaximumLength(4000);
        RuleFor(request => request.WorkPerformed).MaximumLength(4000);
        RuleFor(request => request.MileageAtService).GreaterThanOrEqualTo(0).When(request => request.MileageAtService.HasValue);
        RuleFor(request => request.LaborHours).InclusiveBetween(0, 10000);
        RuleFor(request => request.LaborRate).InclusiveBetween(0, 10000000);
        RuleFor(request => request.PartsTotal).InclusiveBetween(0, 100000000);
    }
}
