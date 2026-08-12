using System.Security.Cryptography;
using System.Text;

namespace GarageHub.Application.Common.Caching;

public static class CacheKeys
{
    public const string CustomerListVersion = "customers:list:version";
    public const string LowStockListVersion = "inventory:low-stock:version";

    public static string CustomerPage(string version, int page, int pageSize, string? search) =>
        $"customers:list:{version}:{page}:{pageSize}:{Hash(search)}";

    public static string LowStockPage(
        string version,
        int page,
        int pageSize,
        string? search,
        Guid? supplierId) =>
        $"inventory:low-stock:{version}:{page}:{pageSize}:{supplierId?.ToString("N") ?? "all"}:{Hash(search)}";

    private static string Hash(string? value)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)))[..16];
    }
}
