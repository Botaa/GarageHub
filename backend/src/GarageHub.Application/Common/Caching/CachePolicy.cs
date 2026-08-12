namespace GarageHub.Application.Common.Caching;

internal static class CachePolicy
{
    public static readonly TimeSpan CustomerListExpiration = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan LowStockExpiration = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan VersionExpiration = TimeSpan.FromDays(1);

    public static Task<string> GetVersionAsync(
        ICacheService cache,
        string key,
        CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(
            key,
            _ => Task.FromResult(Guid.NewGuid().ToString("N")),
            VersionExpiration,
            cancellationToken);
}
