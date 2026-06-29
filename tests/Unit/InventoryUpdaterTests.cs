using System;
using InventoryService.Domain;
using Xunit;

namespace InventoryService.Unit.Tests;

[Trait("Category", "Unit")]
public class InventoryUpdaterTests
{
    [Theory]
    [InlineData(10, 1, 9)]
    [InlineData(10, 3, 7)]
    [InlineData(5, 5, 0)]
    public void Decrement_ReducesStock(int start, int qty, int expected)
    {
        Assert.Equal(expected, InventoryUpdater.Decrement(start, qty));
    }

    [Fact]
    public void Decrement_ClampsAtZero()
    {
        Assert.Equal(0, InventoryUpdater.Decrement(2, 5));
    }

    [Fact]
    public void Decrement_RejectsNegativeQuantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => InventoryUpdater.Decrement(10, -1));
    }
}
