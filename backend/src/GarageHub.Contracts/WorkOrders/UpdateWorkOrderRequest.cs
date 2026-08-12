namespace GarageHub.Contracts.WorkOrders;

public sealed record UpdateWorkOrderRequest(
    Guid? AssignedMechanicId,
    string ReportedIssue,
    string? Diagnosis,
    string? WorkPerformed,
    int? MileageAtService,
    decimal LaborHours,
    decimal LaborRate,
    decimal PartsTotal);
