namespace GarageHub.Contracts.Appointments;

public sealed record AppointmentResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    Guid VehicleId,
    string VehicleName,
    string LicensePlate,
    DateTime ScheduledStart,
    int EstimatedDurationMinutes,
    string ProblemDescription,
    string Status,
    string? Notes,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
