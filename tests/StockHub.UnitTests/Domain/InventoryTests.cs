using System;
using StockHub.Domain.Entities;
using StockHub.Domain.Exceptions;
using Xunit;

namespace StockHub.UnitTests.Domain;

public class InventoryTests
{
    [Fact]
    public void NewInventory_ShouldStartAtZero()
    {
        var warehouseId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var inventory = new Inventory(warehouseId, productId);

        Assert.Equal(warehouseId, inventory.WarehouseId);
        Assert.Equal(productId, inventory.ProductId);
        Assert.Equal(0m, inventory.Quantity);
    }

    [Fact]
    public void IncreaseAndDecrease_ShouldUpdateQuantity()
    {
        var inventory = new Inventory(
            Guid.NewGuid(), Guid.NewGuid());

        inventory.Increase(100m);
        inventory.Decrease(30m);

        Assert.Equal(70m, inventory.Quantity);
        Assert.NotNull(inventory.UpdatedAtUtc);
    }

    [Fact]
    public void InvalidQuantity_ShouldBeRejected()
    {
        var inventory = new Inventory(
            Guid.NewGuid(), Guid.NewGuid());

        Assert.ThrowsAny<ArgumentException>(
            () => inventory.Increase(0m));

        Assert.ThrowsAny<ArgumentException>(
            () => inventory.Increase(-10m));

        Assert.ThrowsAny<ArgumentException>(
            () => inventory.Decrease(0m));

        Assert.ThrowsAny<ArgumentException>(
            () => inventory.Decrease(-10m));

        Assert.Equal(0m, inventory.Quantity);
    }

    [Fact]
    public void Decrease_InsufficientStock_ShouldThrowDomainException()
    {
        var inventory = new Inventory(
            Guid.NewGuid(), Guid.NewGuid());

        inventory.Increase(20m);

        var exception = Assert.Throws<DomainException>(
            () => inventory.Decrease(30m));

        Assert.Equal(
            DomainErrorCodes.InsufficientInventory,
            exception.ErrorCode);

        Assert.Equal(20m, inventory.Quantity);
    }

    [Fact]
    public void Decrease_ExactStock_ShouldReturnZero()
    {
        var inventory = new Inventory(
            Guid.NewGuid(), Guid.NewGuid());

        inventory.Increase(50m);
        inventory.Decrease(50m);

        Assert.Equal(0m, inventory.Quantity);
    }
}