namespace GarageHub.Contracts.Dashboard;

public sealed record DashboardSummaryResponse(
    int TodayAppointments,
    int ActiveWorkOrders,
    int ReadyForPickup,
    int LowStockItems,
    decimal? MonthlyRevenue);

public sealed record DashboardStatusCountResponse(string Status, int Count);

public sealed record DashboardWorkOrderResponse(
    Guid Id,
    string WorkOrderNumber,
    string CustomerName,
    string LicensePlate,
    string VehicleName,
    string ReportedIssue,
    string Status,
    string? MechanicName,
    DateTime CreatedAt);

public sealed record DashboardAppointmentResponse(
    Guid Id,
    string CustomerName,
    string LicensePlate,
    string VehicleName,
    DateTime ScheduledStart,
    int EstimatedDurationMinutes,
    string ProblemDescription,
    string Status);

public sealed record DashboardMechanicWorkloadResponse(Guid MechanicId, string MechanicName, int ActiveWorkOrders);

public sealed record DashboardResponse(
    DashboardSummaryResponse Summary,
    IReadOnlyList<DashboardStatusCountResponse> WorkOrdersByStatus,
    IReadOnlyList<DashboardWorkOrderResponse> RecentWorkOrders,
    IReadOnlyList<DashboardAppointmentResponse> TodaySchedule,
    IReadOnlyList<DashboardMechanicWorkloadResponse> MechanicWorkload,
    DateTime GeneratedAt);
