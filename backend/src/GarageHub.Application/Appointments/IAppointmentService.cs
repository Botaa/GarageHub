using GarageHub.Contracts.Appointments;
using GarageHub.Contracts.Common;

namespace GarageHub.Application.Appointments;

public interface IAppointmentService
{
    Task<PagedResponse<AppointmentResponse>> GetPageAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? until,
        string? status,
        Guid? customerId,
        Guid? vehicleId,
        CancellationToken cancellationToken);
    Task<AppointmentResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateAppointmentRequest request, Guid createdByUserId, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateAppointmentRequest request, CancellationToken cancellationToken);
    Task ChangeStatusAsync(Guid id, ChangeAppointmentStatusRequest request, CancellationToken cancellationToken);
}
