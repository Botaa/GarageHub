using GarageHub.Contracts.Inventory;

namespace GarageHub.Contracts.WorkOrders;

public sealed record WorkOrderStatusHistoryResponse(
    string? FromStatus, string ToStatus, string ChangedByName, DateTime CreatedAt);

public sealed record WorkOrderResponse(
    Guid Id,
    string WorkOrderNumber,
    Guid CustomerId,
    string CustomerName,
    Guid VehicleId,
    string VehicleName,
    string LicensePlate,
    Guid AppointmentId,
    Guid? AssignedMechanicId,
    string? AssignedMechanicName,
    string ReportedIssue,
    string? Diagnosis,
    string? WorkPerformed,
    string Status,
    int? MileageAtService,
    decimal LaborHours,
    decimal LaborRate,
    decimal LaborTotal,
    decimal PartsTotal,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime? ClosedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<WorkOrderStatusHistoryResponse> StatusHistory,
    IReadOnlyList<WorkOrderItemResponse> Items);
