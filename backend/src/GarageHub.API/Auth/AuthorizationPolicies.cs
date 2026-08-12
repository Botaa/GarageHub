namespace GarageHub.API.Auth;

internal static class AuthorizationPolicies
{
    public const string AdminOnly = nameof(AdminOnly);
    public const string CustomerAccess = nameof(CustomerAccess);
    public const string VehicleRead = nameof(VehicleRead);
    public const string VehicleWrite = nameof(VehicleWrite);
    public const string AppointmentAccess = nameof(AppointmentAccess);
    public const string WorkOrderAccess = nameof(WorkOrderAccess);
    public const string WorkOrderCreate = nameof(WorkOrderCreate);
    public const string WorkOrderStatus = nameof(WorkOrderStatus);
    public const string InventoryRead = nameof(InventoryRead);
    public const string InventoryManage = nameof(InventoryManage);
    public const string InventoryUsage = nameof(InventoryUsage);
    public const string InvoiceAccess = nameof(InvoiceAccess);
}
