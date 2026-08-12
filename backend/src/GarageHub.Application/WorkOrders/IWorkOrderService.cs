using GarageHub.Contracts.Common;
using GarageHub.Contracts.WorkOrders;

namespace GarageHub.Application.WorkOrders;

public interface IWorkOrderService
{
    Task<PagedResponse<WorkOrderResponse>> GetPageAsync(int page, int pageSize, string? status, Guid? mechanicId, string? search, Guid currentUserId, bool isMechanic, CancellationToken cancellationToken);
    Task<WorkOrderResponse> GetByIdAsync(Guid id, Guid currentUserId, bool isMechanic, CancellationToken cancellationToken);
    Task<IReadOnlyList<WorkOrderMechanicResponse>> GetMechanicsAsync(CancellationToken cancellationToken);
    Task<Guid> CreateFromAppointmentAsync(CreateWorkOrderRequest request, Guid createdByUserId, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateWorkOrderRequest request, Guid currentUserId, bool isMechanic, CancellationToken cancellationToken);
    Task ChangeStatusAsync(Guid id, ChangeWorkOrderStatusRequest request, Guid changedByUserId, bool isMechanic, CancellationToken cancellationToken);
}
