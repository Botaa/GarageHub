using GarageHub.Application.Vehicles;
using GarageHub.Contracts.Vehicles;

namespace GarageHub.Application.Tests;

public sealed class CreateVehicleRequestValidatorTests
{
    [Fact]
    public async Task Validate_rejects_invalid_vehicle()
    {
        var validator = new CreateVehicleRequestValidator();
        var request = new CreateVehicleRequest(
            Guid.Empty, string.Empty, null, string.Empty, string.Empty, 1800, -1, null, null, null);

        var result = await validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.CustomerId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.LicensePlate));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Make));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Model));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Year));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Mileage));
    }

    [Fact]
    public async Task Validate_accepts_valid_vehicle()
    {
        var validator = new CreateVehicleRequestValidator();
        var request = new CreateVehicleRequest(
            Guid.NewGuid(), "ABC-123", null, "Volkswagen", "Golf", 2016, 185000, "Dízel", null, null);

        var result = await validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }
}
