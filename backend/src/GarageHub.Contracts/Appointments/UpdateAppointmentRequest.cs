namespace GarageHub.Contracts.Appointments;

public sealed record UpdateAppointmentRequest(
    Guid CustomerId,
    Guid VehicleId,
    DateTime ScheduledStart,
    int EstimatedDurationMinutes,
    string ProblemDescription,
    string? Notes);
