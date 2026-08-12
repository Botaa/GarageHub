using FluentValidation;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Contracts.Auth;
using GarageHub.Domain.Users;

namespace GarageHub.Application.Auth;

internal sealed class AuthService(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordService passwordService,
    ITokenService tokenService,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshTokenRequest> refreshValidator,
    IValidator<LogoutRequest> logoutValidator) : IAuthService
{
    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(loginValidator, request, cancellationToken);
        var user = await userRepository.GetByEmailAsync(
            User.NormalizeEmail(request.Email), cancellationToken);

        if (user is null || !user.IsActive ||
            !passwordService.Verify(user, user.PasswordHash, request.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return await CreateSessionAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(refreshValidator, request, cancellationToken);
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken);
        var storedToken = await refreshTokenRepository.GetByHashAsync(tokenHash, cancellationToken);

        if (storedToken is null || !storedToken.IsUsable(DateTime.UtcNow) || !storedToken.User.IsActive)
        {
            throw new UnauthorizedException("The refresh token is invalid or expired.");
        }

        storedToken.Revoke();
        return await CreateSessionAsync(storedToken.User, cancellationToken);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
    {
        await ValidateAsync(logoutValidator, request, cancellationToken);
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken);
        var storedToken = await refreshTokenRepository.GetByHashAsync(tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return;
        }

        storedToken.Revoke();
        await refreshTokenRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthResponse> CreateSessionAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var accessToken = tokenService.CreateAccessToken(user);
        var issuedRefreshToken = tokenService.CreateRefreshToken();
        var refreshToken = RefreshToken.Create(
            user.Id,
            issuedRefreshToken.TokenHash,
            issuedRefreshToken.ExpiresAt);

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            accessToken.Token,
            issuedRefreshToken.Token,
            accessToken.ExpiresAt,
            new AuthUserResponse(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Role.ToString()));
    }

    private static async Task ValidateAsync<T>(
        IValidator<T> validator,
        T model,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(model, cancellationToken);
        if (!result.IsValid)
        {
            throw new RequestValidationException(result.Errors);
        }
    }
}
