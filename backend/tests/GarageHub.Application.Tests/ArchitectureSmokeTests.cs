using GarageHub.Application.Customers;
using GarageHub.Contracts.Customers;

namespace GarageHub.Application.Tests;

public sealed class CreateCustomerRequestValidatorTests
{
    [Fact]
    public async Task Validate_rejects_missing_required_fields()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = new CreateCustomerRequest(
            string.Empty,
            string.Empty,
            "not-an-email",
            string.Empty,
            null,
            null,
            null,
            null);

        var result = await validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.FirstName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.LastName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Email));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.PhoneNumber));
    }

    [Fact]
    public async Task Validate_accepts_valid_customer()
    {
        var validator = new CreateCustomerRequestValidator();
        var request = new CreateCustomerRequest(
            "Péter",
            "Kovács",
            "peter@example.com",
            "+36301234567",
            null,
            "Veszprém",
            "8200",
            null);

        var result = await validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }
}
