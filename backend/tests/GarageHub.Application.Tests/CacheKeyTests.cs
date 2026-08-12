using GarageHub.Application.Common.Caching;

namespace GarageHub.Application.Tests;

public sealed class CacheKeyTests
{
    [Fact]
    public void Customer_key_normalizes_search_text()
    {
        var version = Guid.NewGuid().ToString("N");

        var first = CacheKeys.CustomerPage(version, 1, 20, "  kovacs ");
        var second = CacheKeys.CustomerPage(version, 1, 20, "KOVACS");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Version_change_creates_a_new_cache_namespace()
    {
        var first = CacheKeys.LowStockPage("version-one", 1, 100, null, null);
        var second = CacheKeys.LowStockPage("version-two", 1, 100, null, null);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Query_dimensions_are_part_of_the_cache_key()
    {
        var version = Guid.NewGuid().ToString("N");
        var supplierId = Guid.NewGuid();

        var defaultPage = CacheKeys.LowStockPage(version, 1, 100, null, null);
        var filteredPage = CacheKeys.LowStockPage(version, 2, 25, "filter", supplierId);

        Assert.NotEqual(defaultPage, filteredPage);
    }
}
