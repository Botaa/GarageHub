using GarageHub.Domain.Appointments;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.Dashboard;

public sealed record DashboardWorkOrderSnapshot(
    Guid Id,
    string WorkOrderNumber,
    string CustomerName,
    string LicensePlate,
    string VehicleName,
    string ReportedIssue,
    WorkOrderStatus Status,
    string? MechanicName,
    DateTime CreatedAt);

public sealed record DashboardAppointmentSnapshot(
    Guid Id,
    string CustomerName,
    string LicensePlate,
    string VehicleName,
    DateTime ScheduledStart,
    int EstimatedDurationMinutes,
    string ProblemDescription,
    AppointmentStatus Status);

public sealed record DashboardMechanicSnapshot(Guid MechanicId, string MechanicName, int ActiveWorkOrders);

public sealed record DashboardSnapshot(
    int TodayAppointments,
    int ActiveWorkOrders,
    int ReadyForPickup,
    int LowStockItems,
    decimal? MonthlyRevenue,
    IReadOnlyList<(WorkOrderStatus Status, int Count)> WorkOrdersByStatus,
    IReadOnlyList<DashboardWorkOrderSnapshot> RecentWorkOrders,
    IReadOnlyList<DashboardAppointmentSnapshot> TodaySchedule,
    IReadOnlyList<DashboardMechanicSnapshot> MechanicWorkload);
