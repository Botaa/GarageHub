namespace GarageHub.Contracts.Vehicles;

public sealed record VehicleResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string LicensePlate,
    string? Vin,
    string Make,
    string Model,
    int? Year,
    int Mileage,
    string? FuelType,
    string? EngineCode,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
