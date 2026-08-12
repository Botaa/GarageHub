namespace GarageHub.Contracts.Appointments;

public sealed record CreateAppointmentRequest(
    Guid CustomerId,
    Guid VehicleId,
    DateTime ScheduledStart,
    int EstimatedDurationMinutes,
    string ProblemDescription,
    string? Notes);
