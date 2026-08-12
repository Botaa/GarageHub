namespace GarageHub.API.Auth;

internal sealed class JwtOptions
{
    public string Issuer { get; init; } = "GarageHub";
    public string Audience { get; init; } = "GarageHub.Web";
    public string Secret { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
}
