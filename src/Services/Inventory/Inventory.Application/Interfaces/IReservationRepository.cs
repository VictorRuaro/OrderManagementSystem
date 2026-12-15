using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}