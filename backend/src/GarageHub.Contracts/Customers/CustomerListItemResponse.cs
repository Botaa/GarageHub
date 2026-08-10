namespace GarageHub.Contracts.Customers;

public sealed record CustomerListItemResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string PhoneNumber,
    int VehicleCount);
