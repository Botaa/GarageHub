using GarageHub.Domain.Common;

namespace GarageHub.Domain.Users;

public sealed class RefreshToken : Entity
{
    private RefreshToken()
    {
    }

    private RefreshToken(Guid userId, string tokenHash, DateTime expiresAt)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsUsable(DateTime now) => RevokedAt is null && ExpiresAt > now;

    public static RefreshToken Create(Guid userId, string tokenHash, DateTime expiresAt) =>
        new(userId, tokenHash, expiresAt);

    public void Revoke()
    {
        RevokedAt ??= DateTime.UtcNow;
    }
}
