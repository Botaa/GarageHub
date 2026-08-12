using GarageHub.Application.Appointments;
using GarageHub.Contracts.Appointments;

namespace GarageHub.Application.Tests;

public sealed class AppointmentValidatorTests
{
    [Fact]
    public async Task Create_validator_rejects_invalid_appointment()
    {
        var request = new CreateAppointmentRequest(
            Guid.Empty, Guid.Empty, DateTime.UtcNow.AddMinutes(-1), 5, string.Empty, null);

        var result = await new CreateAppointmentRequestValidator().ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.CustomerId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.VehicleId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.ScheduledStart));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.EstimatedDurationMinutes));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.ProblemDescription));
    }

    [Fact]
    public async Task Status_validator_rejects_unknown_status()
    {
        var result = await new ChangeAppointmentStatusRequestValidator()
            .ValidateAsync(new ChangeAppointmentStatusRequest("InProgress"));

        Assert.False(result.IsValid);
    }
}
