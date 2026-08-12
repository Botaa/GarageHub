using GarageHub.Contracts.Dashboard;

namespace GarageHub.Application.Dashboard;

internal sealed class DashboardService(IDashboardRepository repository) : IDashboardService
{
    private static readonly TimeZoneInfo BusinessTimeZone = ResolveBusinessTimeZone();

    public async Task<DashboardResponse> GetAsync(Guid currentUserId, string role, CancellationToken cancellationToken)
    {
        var nowUtc = DateTime.UtcNow;
        var localNow = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, BusinessTimeZone);
        var todayStartUtc = ToUtc(localNow.Date);
        var tomorrowStartUtc = ToUtc(localNow.Date.AddDays(1));
        var monthStartUtc = ToUtc(new DateTime(localNow.Year, localNow.Month, 1));
        var isMechanic = role.Equals("Mechanic", StringComparison.OrdinalIgnoreCase);
        var includeFinancials = role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
            || role.Equals("Manager", StringComparison.OrdinalIgnoreCase);

        var snapshot = await repository.GetAsync(
            isMechanic ? currentUserId : null,
            !isMechanic,
            includeFinancials,
            nowUtc,
            todayStartUtc,
            tomorrowStartUtc,
            monthStartUtc,
            cancellationToken);

        return new DashboardResponse(
            new DashboardSummaryResponse(
                snapshot.TodayAppointments,
                snapshot.ActiveWorkOrders,
                snapshot.ReadyForPickup,
                snapshot.LowStockItems,
                snapshot.MonthlyRevenue),
            snapshot.WorkOrdersByStatus.Select(item => new DashboardStatusCountResponse(item.Status.ToString(), item.Count)).ToArray(),
            snapshot.RecentWorkOrders.Select(item => new DashboardWorkOrderResponse(
                item.Id, item.WorkOrderNumber, item.CustomerName, item.LicensePlate, item.VehicleName,
                item.ReportedIssue, item.Status.ToString(), item.MechanicName, item.CreatedAt)).ToArray(),
            snapshot.TodaySchedule.Select(item => new DashboardAppointmentResponse(
                item.Id, item.CustomerName, item.LicensePlate, item.VehicleName, item.ScheduledStart,
                item.EstimatedDurationMinutes, item.ProblemDescription, item.Status.ToString())).ToArray(),
            snapshot.MechanicWorkload.Select(item => new DashboardMechanicWorkloadResponse(
                item.MechanicId, item.MechanicName, item.ActiveWorkOrders)).ToArray(),
            nowUtc);
    }

    private static DateTime ToUtc(DateTime local) => TimeZoneInfo.ConvertTimeToUtc(
        DateTime.SpecifyKind(local, DateTimeKind.Unspecified), BusinessTimeZone);

    private static TimeZoneInfo ResolveBusinessTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("Central Europe Standard Time"); }
    }
}
