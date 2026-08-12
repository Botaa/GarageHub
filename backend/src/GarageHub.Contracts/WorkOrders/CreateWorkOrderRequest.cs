namespace GarageHub.Contracts.WorkOrders;

public sealed record CreateWorkOrderRequest(Guid AppointmentId, Guid? AssignedMechanicId, int? MileageAtService);
