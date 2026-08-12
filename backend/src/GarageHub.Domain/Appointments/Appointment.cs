using GarageHub.Domain.Common;
using GarageHub.Domain.Customers;
using GarageHub.Domain.Users;
using GarageHub.Domain.Vehicles;

namespace GarageHub.Domain.Appointments;

public sealed class Appointment : Entity
{
    private Appointment()
    {
    }

    private Appointment(
        Guid customerId,
        Guid vehicleId,
        DateTime scheduledStart,
        int estimatedDurationMinutes,
        string problemDescription,
        string? notes,
        Guid createdByUserId)
    {
        EnsureValid(scheduledStart, estimatedDurationMinutes, problemDescription);
        CustomerId = customerId;
        VehicleId = vehicleId;
        ScheduledStart = scheduledStart.ToUniversalTime();
        EstimatedDurationMinutes = estimatedDurationMinutes;
        ProblemDescription = problemDescription.Trim();
        Notes = NormalizeOptional(notes);
        CreatedByUserId = createdByUserId;
        Status = AppointmentStatus.Requested;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Guid VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = null!;
    public DateTime ScheduledStart { get; private set; }
    public int EstimatedDurationMinutes { get; private set; }
    public string ProblemDescription { get; private set; } = string.Empty;
    public AppointmentStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public static Appointment Create(
        Guid customerId,
        Guid vehicleId,
        DateTime scheduledStart,
        int estimatedDurationMinutes,
        string problemDescription,
        string? notes,
        Guid createdByUserId) =>
        new(customerId, vehicleId, scheduledStart, estimatedDurationMinutes,
            problemDescription, notes, createdByUserId);

    public bool CanChangeStatusTo(AppointmentStatus nextStatus) => Status switch
    {
        AppointmentStatus.Requested => nextStatus is AppointmentStatus.Confirmed or AppointmentStatus.Cancelled,
        AppointmentStatus.Confirmed => nextStatus is AppointmentStatus.Completed or AppointmentStatus.Cancelled,
        _ => false,
    };

    public void ChangeStatus(AppointmentStatus nextStatus)
    {
        Status = nextStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(
        Guid customerId,
        Guid vehicleId,
        DateTime scheduledStart,
        int estimatedDurationMinutes,
        string problemDescription,
        string? notes)
    {
        EnsureValid(scheduledStart, estimatedDurationMinutes, problemDescription);
        CustomerId = customerId;
        VehicleId = vehicleId;
        ScheduledStart = scheduledStart.ToUniversalTime();
        EstimatedDurationMinutes = estimatedDurationMinutes;
        ProblemDescription = problemDescription.Trim();
        Notes = NormalizeOptional(notes);
        UpdatedAt = DateTime.UtcNow;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void EnsureValid(
        DateTime scheduledStart,
        int estimatedDurationMinutes,
        string problemDescription)
    {
        if (scheduledStart.ToUniversalTime() <= DateTime.UtcNow)
        {
            throw new ArgumentOutOfRangeException(nameof(scheduledStart));
        }
        if (estimatedDurationMinutes is < 15 or > 1440)
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedDurationMinutes));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(problemDescription);
    }
}
