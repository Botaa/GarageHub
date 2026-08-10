using GarageHub.Domain.Vehicles;

namespace GarageHub.Domain.Tests;

public sealed class VehicleTests
{
    [Fact]
    public void Create_normalizes_vehicle_identifiers()
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(),
            "  abc-123 ",
            " wvwzzz1jzxw000001 ",
            " Volkswagen ",
            " Golf ",
            2016,
            185000,
            " Dízel ",
            " cffb ",
            null);

        Assert.Equal("ABC-123", vehicle.LicensePlate);
        Assert.Equal("WVWZZZ1JZXW000001", vehicle.Vin);
        Assert.Equal("Volkswagen", vehicle.Make);
        Assert.Equal("CFFB", vehicle.EngineCode);
        Assert.False(vehicle.IsArchived);
    }

    [Fact]
    public void Create_rejects_negative_mileage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Vehicle.Create(
            Guid.NewGuid(), "ABC-123", null, "Volkswagen", "Golf", 2016, -1, null, null, null));
    }

    [Fact]
    public void Archive_marks_vehicle_as_archived()
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(), "ABC-123", null, "Volkswagen", "Golf", 2016, 185000, null, null, null);

        vehicle.Archive();

        Assert.True(vehicle.IsArchived);
        Assert.NotNull(vehicle.UpdatedAt);
    }
}
