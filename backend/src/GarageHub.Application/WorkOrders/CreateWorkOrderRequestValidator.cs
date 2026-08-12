using FluentValidation;
using GarageHub.Contracts.WorkOrders;

namespace GarageHub.Application.WorkOrders;

public sealed class CreateWorkOrderRequestValidator : AbstractValidator<CreateWorkOrderRequest>
{
    public CreateWorkOrderRequestValidator()
    {
        RuleFor(request => request.AppointmentId).NotEmpty();
        RuleFor(request => request.MileageAtService).GreaterThanOrEqualTo(0).When(request => request.MileageAtService.HasValue);
    }
}
