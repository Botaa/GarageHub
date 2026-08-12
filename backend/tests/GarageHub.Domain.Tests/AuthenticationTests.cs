using GarageHub.Domain.Users;

namespace GarageHub.Domain.Tests;

public sealed class AuthenticationTests
{
    [Fact]
    public void Create_normalizes_user_email()
    {
        var user = User.Create(" Admin@GarageHub.Local ", "GarageHub", "Admin", UserRole.Admin);

        Assert.Equal("admin@garagehub.local", user.Email);
        Assert.True(user.IsActive);
        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Fact]
    public void Revoke_makes_refresh_token_unusable()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "HASH", DateTime.UtcNow.AddDays(1));

        token.Revoke();

        Assert.NotNull(token.RevokedAt);
        Assert.False(token.IsUsable(DateTime.UtcNow));
    }
}
