using InventoryService.Domain;
using Xunit;

namespace InventoryService.Unit.Tests;

[Trait("Category", "Unit")]
public class InventorySearchTests
{
    private static readonly InventoryItem Item = new()
    {
        Sku = "SKU-001",
        Name = "Red Widget",
        Stock = 10
    };

    [Theory]
    [InlineData("red")]
    [InlineData("WIDGET")]
    [InlineData("Red Widget")]
    [InlineData("sku-001")]
    [InlineData("  red  ")]
    public void Matches_ReturnsTrue_ForSubstringOfNameOrSku(string query)
    {
        Assert.True(InventorySearch.Matches(Item, query));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("blue")]
    [InlineData("SKU-002")]
    public void Matches_ReturnsFalse_WhenQueryIsBlankOrNotFound(string? query)
    {
        Assert.False(InventorySearch.Matches(Item, query));
    }
}
