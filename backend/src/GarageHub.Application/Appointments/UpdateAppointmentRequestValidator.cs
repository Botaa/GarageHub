using FluentValidation;
using GarageHub.Contracts.Appointments;

namespace GarageHub.Application.Appointments;

public sealed class UpdateAppointmentRequestValidator : AbstractValidator<UpdateAppointmentRequest>
{
    public UpdateAppointmentRequestValidator()
    {
        RuleFor(appointment => appointment.CustomerId).NotEmpty();
        RuleFor(appointment => appointment.VehicleId).NotEmpty();
        RuleFor(appointment => appointment.ScheduledStart)
            .Must(value => value.ToUniversalTime() > DateTime.UtcNow)
            .WithMessage("The appointment must be scheduled in the future.");
        RuleFor(appointment => appointment.EstimatedDurationMinutes).InclusiveBetween(15, 1440);
        RuleFor(appointment => appointment.ProblemDescription).NotEmpty().MaximumLength(2000);
        RuleFor(appointment => appointment.Notes).MaximumLength(2000);
    }
}
