using GarageHub.Contracts.Dashboard;

namespace GarageHub.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(Guid currentUserId, string role, CancellationToken cancellationToken);
}
