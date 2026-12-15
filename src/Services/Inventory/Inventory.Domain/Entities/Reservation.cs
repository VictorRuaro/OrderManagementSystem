
using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities;

public sealed class Reservation
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public Guid OrderId { get; private set; }

    public int Quantity { get; private set; }

    public ReservationStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? CompletedAtUtc { get; private set; }

    private Reservation()
    {
    }

    internal Reservation(
        Guid id,
        Guid productId,
        Guid orderId,
        int quantity)
    {
        if (id == Guid.Empty ||
            productId == Guid.Empty ||
            orderId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores son obligatorios.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity));
        }

        Id = id;
        ProductId = productId;
        OrderId = orderId;
        Quantity = quantity;
        Status = ReservationStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    internal void Confirm()
    {
        EnsurePending();

        Status = ReservationStatus.Confirmed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    internal void Release()
    {
        EnsurePending();

        Status = ReservationStatus.Released;
        CompletedAtUtc = DateTime.UtcNow;
    }

    private void EnsurePending()
    {
        if (Status != ReservationStatus.Pending)
        {
            throw new InventoryConflictException(
                $"La reserva {Id} no está pendiente.");
        }
    }
}