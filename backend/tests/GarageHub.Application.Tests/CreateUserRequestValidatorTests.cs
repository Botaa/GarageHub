using GarageHub.Application.Users;
using GarageHub.Contracts.Users;

namespace GarageHub.Application.Tests;

public sealed class CreateUserRequestValidatorTests
{
    [Fact]
    public async Task Validate_rejects_unknown_role_and_weak_password()
    {
        var request = new CreateUserRequest(
            "user@example.com", "password", "Test", "User", "Owner");

        var result = await new CreateUserRequestValidator().ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Role));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Password));
    }

    [Fact]
    public async Task Validate_accepts_supported_role_and_strong_password()
    {
        var request = new CreateUserRequest(
            "mechanic@example.com", "GarageHub123!", "Test", "Mechanic", "Mechanic");

        var result = await new CreateUserRequestValidator().ValidateAsync(request);

        Assert.True(result.IsValid);
    }
}
