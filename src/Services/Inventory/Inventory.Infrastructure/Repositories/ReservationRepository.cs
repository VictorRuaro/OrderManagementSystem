
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public sealed class ReservationRepository(
    InventoryDbContext context)
    : IReservationRepository
{
    public Task<Reservation?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Reservations
            .FirstOrDefaultAsync(
                reservation => reservation.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default)
    {
        await context.Reservations.AddAsync(
            reservation,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>>
        GetByOrderIdAsync(
            Guid orderId,
            CancellationToken cancellationToken = default)
    {
        return await context.Reservations
            .AsNoTracking()
            .Where(reservation =>
                reservation.OrderId == orderId)
            .OrderBy(reservation =>
                reservation.CreatedAtUtc)
            .ThenBy(reservation =>
                reservation.Id)
            .ToListAsync(cancellationToken);
    }
}
