using GarageHub.Application.Auth;
using GarageHub.Contracts.Auth;

namespace GarageHub.Application.Tests;

public sealed class AuthenticationValidatorTests
{
    [Fact]
    public async Task Login_validator_rejects_invalid_credentials_shape()
    {
        var result = await new LoginRequestValidator()
            .ValidateAsync(new LoginRequest("invalid", string.Empty));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(LoginRequest.Email));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(LoginRequest.Password));
    }

    [Fact]
    public async Task Refresh_validator_requires_token()
    {
        var result = await new RefreshTokenRequestValidator()
            .ValidateAsync(new RefreshTokenRequest(string.Empty));

        Assert.False(result.IsValid);
    }
}
