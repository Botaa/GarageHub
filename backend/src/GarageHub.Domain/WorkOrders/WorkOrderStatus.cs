namespace GarageHub.Domain.WorkOrders;

public enum WorkOrderStatus
{
    Open,
    WaitingForParts,
    InRepair,
    ReadyForPickup,
    Closed,
    Cancelled,
}
