namespace GarageHub.Contracts.Customers;

public sealed record UpdateCustomerRequest(
    string FirstName,
    string LastName,
    string? Email,
    string PhoneNumber,
    string? AddressLine,
    string? City,
    string? PostalCode,
    string? Notes);
