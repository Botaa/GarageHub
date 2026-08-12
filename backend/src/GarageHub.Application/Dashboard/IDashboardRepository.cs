namespace GarageHub.Application.Dashboard;

public interface IDashboardRepository
{
    Task<DashboardSnapshot> GetAsync(
        Guid? mechanicId,
        bool includeSchedule,
        bool includeFinancials,
        DateTime nowUtc,
        DateTime todayStartUtc,
        DateTime tomorrowStartUtc,
        DateTime monthStartUtc,
        CancellationToken cancellationToken);
}
