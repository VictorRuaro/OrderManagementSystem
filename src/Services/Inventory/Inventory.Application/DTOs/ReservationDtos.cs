
namespace Inventory.Application.DTOs;

public sealed record CreateReservationRequest(
    Guid ReservationId,
    Guid ProductId,
    Guid OrderId,
    int Quantity);

public sealed record ReservationResponse(
    Guid Id,
    Guid ProductId,
    Guid OrderId,
    int Quantity,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);

public sealed record ReservationResult(
    ReservationResponse Reservation,
    bool Created);