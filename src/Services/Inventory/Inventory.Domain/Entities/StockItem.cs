
using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities;

public sealed class StockItem
{
    public Guid ProductId { get; private set; }

    public int OnHandQuantity { get; private set; }

    public int ReservedQuantity { get; private set; }

    public int AvailableQuantity =>
        OnHandQuantity - ReservedQuantity;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private StockItem()
    {
    }

    public StockItem(
        Guid productId,
        int initialQuantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "ProductId es obligatorio.",
                nameof(productId));
        }

        if (initialQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialQuantity));
        }

        ProductId = productId;
        OnHandQuantity = initialQuantity;
        ReservedQuantity = 0;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Receive(int quantity)
    {
        EnsurePositiveQuantity(quantity);

        if (quantity > int.MaxValue - OnHandQuantity)
        {
            throw new InventoryConflictException(
                "Se superó la capacidad del inventario.");
        }

        OnHandQuantity += quantity;

        Touch();
    }

    public void Remove(int quantity)
    {
        EnsurePositiveQuantity(quantity);
        EnsureAvailable(quantity);

        OnHandQuantity -= quantity;

        Touch();
    }

    public Reservation Reserve(
        Guid reservationId,
        Guid orderId,
        int quantity)
    {
        EnsurePositiveQuantity(quantity);
        EnsureAvailable(quantity);

        var reservation = new Reservation(
            reservationId,
            ProductId,
            orderId,
            quantity);

        ReservedQuantity += quantity;

        Touch();

        return reservation;
    }

    public void Confirm(Reservation reservation)
    {
        EnsureOwnership(reservation);

        if (reservation.Status ==
            ReservationStatus.Confirmed)
        {
            return;
        }

        EnsurePendingReservation(reservation);

        reservation.Confirm();

        OnHandQuantity -= reservation.Quantity;
        ReservedQuantity -= reservation.Quantity;

        Touch();
    }

    public void Release(Reservation reservation)
    {
        EnsureOwnership(reservation);

        if (reservation.Status ==
            ReservationStatus.Released)
        {
            return;
        }

        EnsurePendingReservation(reservation);

        reservation.Release();

        ReservedQuantity -= reservation.Quantity;

        Touch();
    }

    private void EnsureAvailable(int quantity)
    {
        if (quantity > AvailableQuantity)
        {
            throw new InsufficientStockException(
                quantity,
                AvailableQuantity);
        }
    }

    private void EnsureOwnership(
        Reservation reservation)
    {
        ArgumentNullException.ThrowIfNull(reservation);

        if (reservation.ProductId != ProductId)
        {
            throw new InventoryConflictException(
                "La reserva pertenece a otro producto.");
        }
    }

    private void EnsurePendingReservation(
        Reservation reservation)
    {
        if (reservation.Status !=
            ReservationStatus.Pending)
        {
            throw new InventoryConflictException(
                "La reserva no está pendiente.");
        }

        if (reservation.Quantity > ReservedQuantity)
        {
            throw new InventoryConflictException(
                "Las cantidades reservadas son inconsistentes.");
        }
    }

    private static void EnsurePositiveQuantity(
        int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "La cantidad debe ser mayor que cero.");
        }
    }

    private void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}