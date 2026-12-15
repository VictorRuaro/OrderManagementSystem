
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;
using Xunit;

namespace Inventory.Domain.Tests;

public sealed class StockItemTests
{
    [Fact]
    public void Reserve_WithAvailableStock_UpdatesQuantities()
    {
        var stock = new StockItem(Guid.NewGuid(), 10);

        var reservation = stock.Reserve(
            Guid.NewGuid(),
            Guid.NewGuid(),
            7);

        Assert.Equal(10, stock.OnHandQuantity);
        Assert.Equal(7, stock.ReservedQuantity);
        Assert.Equal(3, stock.AvailableQuantity);

        Assert.Equal(
            ReservationStatus.Pending,
            reservation.Status);
    }

    [Fact]
    public void Reserve_WithInsufficientStock_ThrowsException()
    {
        var stock = new StockItem(Guid.NewGuid(), 10);

        Assert.Throws<InsufficientStockException>(() =>
            stock.Reserve(
                Guid.NewGuid(),
                Guid.NewGuid(),
                11));

        Assert.Equal(0, stock.ReservedQuantity);
    }

    [Fact]
    public void Confirm_Twice_DoesNotDeductStockTwice()
    {
        var stock = new StockItem(Guid.NewGuid(), 10);

        var reservation = stock.Reserve(
            Guid.NewGuid(),
            Guid.NewGuid(),
            4);

        stock.Confirm(reservation);
        stock.Confirm(reservation);

        Assert.Equal(6, stock.OnHandQuantity);
        Assert.Equal(0, stock.ReservedQuantity);
        Assert.Equal(6, stock.AvailableQuantity);
    }

    [Fact]
    public void Release_RestoresAvailableQuantity()
    {
        var stock = new StockItem(Guid.NewGuid(), 10);

        var reservation = stock.Reserve(
            Guid.NewGuid(),
            Guid.NewGuid(),
            4);

        stock.Release(reservation);

        Assert.Equal(10, stock.OnHandQuantity);
        Assert.Equal(0, stock.ReservedQuantity);
        Assert.Equal(10, stock.AvailableQuantity);
    }

    [Fact]
    public void Release_ConfirmedReservation_ThrowsException()
    {
        var stock = new StockItem(Guid.NewGuid(), 10);

        var reservation = stock.Reserve(
            Guid.NewGuid(),
            Guid.NewGuid(),
            4);

        stock.Confirm(reservation);

        Assert.Throws<InventoryConflictException>(() =>
            stock.Release(reservation));
    }
}
