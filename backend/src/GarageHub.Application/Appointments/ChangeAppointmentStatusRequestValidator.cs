using FluentValidation;
using GarageHub.Contracts.Appointments;
using GarageHub.Domain.Appointments;

namespace GarageHub.Application.Appointments;

public sealed class ChangeAppointmentStatusRequestValidator : AbstractValidator<ChangeAppointmentStatusRequest>
{
    public ChangeAppointmentStatusRequestValidator()
    {
        RuleFor(request => request.Status)
            .NotEmpty()
            .Must(status => Enum.TryParse<AppointmentStatus>(status, true, out _))
            .WithMessage("The selected appointment status is invalid.");
    }
}
