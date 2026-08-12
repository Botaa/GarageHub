using GarageHub.Domain.Common;

namespace GarageHub.Domain.Inventory;

public sealed class Supplier : Entity
{
    private Supplier() { }

    private Supplier(string name, string? email, string? phoneNumber, string? address, string? notes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Email = Normalize(email)?.ToLowerInvariant();
        PhoneNumber = Normalize(phoneNumber);
        Address = Normalize(address);
        Notes = Normalize(notes);
        CreatedAt = DateTime.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Supplier Create(string name, string? email, string? phoneNumber, string? address, string? notes) =>
        new(name, email, phoneNumber, address, notes);

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
