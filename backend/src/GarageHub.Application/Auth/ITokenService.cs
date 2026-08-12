using GarageHub.Domain.Users;

namespace GarageHub.Application.Auth;

public sealed record IssuedAccessToken(string Token, DateTime ExpiresAt);
public sealed record IssuedRefreshToken(string Token, string TokenHash, DateTime ExpiresAt);

public interface ITokenService
{
    IssuedAccessToken CreateAccessToken(User user);
    IssuedRefreshToken CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
