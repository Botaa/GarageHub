using GarageHub.Domain.Appointments;

namespace GarageHub.Application.Appointments;

public interface IAppointmentRepository
{
    Task<(IReadOnlyList<Appointment> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? until,
        AppointmentStatus? status,
        Guid? customerId,
        Guid? vehicleId,
        CancellationToken cancellationToken);
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Appointment appointment, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
