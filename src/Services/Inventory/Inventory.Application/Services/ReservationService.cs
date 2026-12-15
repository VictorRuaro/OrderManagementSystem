
using Inventory.Application.DTOs;
using Inventory.Application.Exceptions;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Exceptions;

namespace Inventory.Application.Services;

public sealed class ReservationService(
    IStockRepository stockRepository,
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ReservationResult> ReserveAsync(
        CreateReservationRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);

        var existing =
            await reservationRepository.GetByIdAsync(
                request.ReservationId,
                cancellationToken);

        if (existing is not null)
        {
            EnsureSameRequest(existing, request);

            return new ReservationResult(
                Map(existing),
                Created: false);
        }

        var stock = await GetRequiredStockAsync(
            request.ProductId,
            cancellationToken);

        var reservation = stock.Reserve(
            request.ReservationId,
            request.OrderId,
            request.Quantity);

        await reservationRepository.AddAsync(
            reservation,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return new ReservationResult(
            Map(reservation),
            Created: true);
    }

    public async Task<ReservationResponse> GetAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await GetRequiredReservationAsync(
            reservationId,
            cancellationToken);

        return Map(reservation);
    }

    public async Task<IReadOnlyList<ReservationResponse>>
        GetByOrderAsync(
            Guid orderId,
            CancellationToken cancellationToken = default)
    {
        var reservations =
            await reservationRepository.GetByOrderIdAsync(
                orderId,
                cancellationToken);

        return reservations.Select(Map).ToList();
    }

    public async Task<ReservationResponse> ConfirmAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation =
            await GetRequiredReservationAsync(
                reservationId,
                cancellationToken);

        var stock = await GetRequiredStockAsync(
            reservation.ProductId,
            cancellationToken);

        stock.Confirm(reservation);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(reservation);
    }

    public async Task<ReservationResponse> ReleaseAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation =
            await GetRequiredReservationAsync(
                reservationId,
                cancellationToken);

        var stock = await GetRequiredStockAsync(
            reservation.ProductId,
            cancellationToken);

        stock.Release(reservation);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(reservation);
    }

    private async Task<StockItem> GetRequiredStockAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return await stockRepository.GetByProductIdAsync(
            productId,
            cancellationToken)
            ?? throw new NotFoundException(
                $"No existe inventario para {productId}.");
    }

    private async Task<Reservation>
        GetRequiredReservationAsync(
            Guid id,
            CancellationToken cancellationToken)
    {
        return await reservationRepository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException(
                $"No existe la reserva {id}.");
    }

    private static void ValidateRequest(
        CreateReservationRequest request)
    {
        if (request.ReservationId == Guid.Empty ||
            request.ProductId == Guid.Empty ||
            request.OrderId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores son obligatorios.");
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Quantity));
        }
    }

    private static void EnsureSameRequest(
        Reservation existing,
        CreateReservationRequest request)
    {
        if (existing.ProductId != request.ProductId ||
            existing.OrderId != request.OrderId ||
            existing.Quantity != request.Quantity)
        {
            throw new InventoryConflictException(
                "El ReservationId ya fue utilizado " +
                "con datos diferentes.");
        }
    }

    private static ReservationResponse Map(
        Reservation reservation)
    {
        return new ReservationResponse(
            reservation.Id,
            reservation.ProductId,
            reservation.OrderId,
            reservation.Quantity,
            reservation.Status.ToString(),
            reservation.CreatedAtUtc,
            reservation.CompletedAtUtc);
    }
}