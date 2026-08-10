using GarageHub.Domain.Common;
using GarageHub.Domain.Vehicles;

namespace GarageHub.Domain.Customers;

public sealed class Customer : Entity
{
    private readonly List<Vehicle> _vehicles = [];

    private Customer()
    {
    }

    private Customer(
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        string? addressLine,
        string? city,
        string? postalCode,
        string? notes)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        AddressLine = addressLine;
        City = city;
        PostalCode = postalCode;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string PhoneNumber { get; private set; } = string.Empty;
    public string? AddressLine { get; private set; }
    public string? City { get; private set; }
    public string? PostalCode { get; private set; }
    public string? Notes { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles;

    public static Customer Create(
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        string? addressLine,
        string? city,
        string? postalCode,
        string? notes)
    {
        return new Customer(
            NormalizeRequired(firstName),
            NormalizeRequired(lastName),
            NormalizeOptional(email),
            NormalizeRequired(phoneNumber),
            NormalizeOptional(addressLine),
            NormalizeOptional(city),
            NormalizeOptional(postalCode),
            NormalizeOptional(notes));
    }

    public void Update(
        string firstName,
        string lastName,
        string? email,
        string phoneNumber,
        string? addressLine,
        string? city,
        string? postalCode,
        string? notes)
    {
        FirstName = NormalizeRequired(firstName);
        LastName = NormalizeRequired(lastName);
        Email = NormalizeOptional(email);
        PhoneNumber = NormalizeRequired(phoneNumber);
        AddressLine = NormalizeOptional(addressLine);
        City = NormalizeOptional(city);
        PostalCode = NormalizeOptional(postalCode);
        Notes = NormalizeOptional(notes);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string NormalizeRequired(string value) => value.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
