namespace GarageHub.Contracts.Customers;

public sealed record CustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string? Email,
    string PhoneNumber,
    string? AddressLine,
    string? City,
    string? PostalCode,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
