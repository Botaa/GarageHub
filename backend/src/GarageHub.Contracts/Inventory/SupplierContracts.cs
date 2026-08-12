namespace GarageHub.Contracts.Inventory;

public sealed record CreateSupplierRequest(string Name, string? Email, string? PhoneNumber, string? Address, string? Notes);
public sealed record CreatedSupplierResponse(Guid Id);
public sealed record SupplierResponse(Guid Id, string Name, string? Email, string? PhoneNumber, string? Address, string? Notes, DateTime CreatedAt);
