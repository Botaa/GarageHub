namespace GarageHub.Contracts.Vehicles;

public sealed record CreateVehicleRequest(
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
