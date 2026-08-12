using FluentValidation;
using GarageHub.Contracts.WorkOrders;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.WorkOrders;

public sealed class ChangeWorkOrderStatusRequestValidator : AbstractValidator<ChangeWorkOrderStatusRequest>
{
    public ChangeWorkOrderStatusRequestValidator()
    {
        RuleFor(request => request.Status)
            .NotEmpty()
            .Must(status => Enum.TryParse<WorkOrderStatus>(status, true, out _))
            .WithMessage("The work order status is invalid.");
    }
}
