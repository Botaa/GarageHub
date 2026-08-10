using GarageHub.Domain.Common;
using GarageHub.Domain.Customers;

namespace GarageHub.Domain.Vehicles;

public sealed class Vehicle : Entity
{
    private Vehicle()
    {
    }

    private Vehicle(
        Guid customerId,
        string licensePlate,
        string? vin,
        string make,
        string model,
        int? year,
        int mileage,
        string? fuelType,
        string? engineCode,
        string? notes)
    {
        CustomerId = customerId;
        LicensePlate = NormalizeLicensePlate(licensePlate);
        Vin = NormalizeUpperOptional(vin);
        Make = NormalizeRequired(make);
        Model = NormalizeRequired(model);
        Year = year;
        Mileage = mileage;
        FuelType = NormalizeOptional(fuelType);
        EngineCode = NormalizeUpperOptional(engineCode);
        Notes = NormalizeOptional(notes);
        CreatedAt = DateTime.UtcNow;
    }

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public string LicensePlate { get; private set; } = string.Empty;
    public string? Vin { get; private set; }
    public string Make { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int? Year { get; private set; }
    public int Mileage { get; private set; }
    public string? FuelType { get; private set; }
    public string? EngineCode { get; private set; }
    public string? Notes { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public static Vehicle Create(
        Guid customerId,
        string licensePlate,
        string? vin,
        string make,
        string model,
        int? year,
        int mileage,
        string? fuelType,
        string? engineCode,
        string? notes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mileage);

        return new Vehicle(
            customerId,
            licensePlate,
            vin,
            make,
            model,
            year,
            mileage,
            fuelType,
            engineCode,
            notes);
    }

    public void Update(
        Guid customerId,
        string licensePlate,
        string? vin,
        string make,
        string model,
        int? year,
        int mileage,
        string? fuelType,
        string? engineCode,
        string? notes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mileage);

        CustomerId = customerId;
        LicensePlate = NormalizeLicensePlate(licensePlate);
        Vin = NormalizeUpperOptional(vin);
        Make = NormalizeRequired(make);
        Model = NormalizeRequired(model);
        Year = year;
        Mileage = mileage;
        FuelType = NormalizeOptional(fuelType);
        EngineCode = NormalizeUpperOptional(engineCode);
        Notes = NormalizeOptional(notes);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string NormalizeLicensePlate(string value) =>
        NormalizeRequired(value).ToUpperInvariant();

    private static string NormalizeRequired(string value) => value.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeUpperOptional(string? value) =>
        NormalizeOptional(value)?.ToUpperInvariant();
}
