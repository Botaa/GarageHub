namespace GarageHub.Contracts.Vehicles;

public sealed record UpdateVehicleRequest(
    Guid CustomerId,
    string LicensePlate,
    string? Vin,
    string Make,
    string Model,
    int? Year,
    int Mileage,
    string? FuelType,
    string? EngineCode,
    string? Notes);
