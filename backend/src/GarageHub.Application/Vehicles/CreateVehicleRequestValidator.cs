using FluentValidation;
using GarageHub.Contracts.Vehicles;

namespace GarageHub.Application.Vehicles;

public sealed class CreateVehicleRequestValidator : AbstractValidator<CreateVehicleRequest>
{
    public CreateVehicleRequestValidator()
    {
        RuleFor(vehicle => vehicle.CustomerId).NotEmpty();
        RuleFor(vehicle => vehicle.LicensePlate).NotEmpty().MaximumLength(20);
        RuleFor(vehicle => vehicle.Vin).MaximumLength(50);
        RuleFor(vehicle => vehicle.Make).NotEmpty().MaximumLength(100);
        RuleFor(vehicle => vehicle.Model).NotEmpty().MaximumLength(100);
        RuleFor(vehicle => vehicle.Year)
            .InclusiveBetween(1886, DateTime.UtcNow.Year + 1)
            .When(vehicle => vehicle.Year.HasValue);
        RuleFor(vehicle => vehicle.Mileage).GreaterThanOrEqualTo(0);
        RuleFor(vehicle => vehicle.FuelType).MaximumLength(50);
        RuleFor(vehicle => vehicle.EngineCode).MaximumLength(100);
        RuleFor(vehicle => vehicle.Notes).MaximumLength(2000);
    }
}
