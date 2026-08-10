namespace GarageHub.Contracts.Vehicles;

public sealed record VehicleListItemResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string LicensePlate,
    string Make,
    string Model,
    int? Year,
    int Mileage,
    string? FuelType);
