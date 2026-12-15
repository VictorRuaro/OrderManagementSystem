
using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(
    ReservationService reservationService)
    : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationResponse>> Reserve(
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await reservationService.ReserveAsync(
            request,
            cancellationToken);

        if (!result.Created)
        {
            return Ok(result.Reservation);
        }

        return CreatedAtAction(
            nameof(Get),
            new { id = result.Reservation.Id },
            result.Reservation);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReservationResponse>> Get(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await reservationService.GetAsync(
            id,
            cancellationToken));
    }

    [HttpGet("orders/{orderId:guid}")]
    public async Task<ActionResult<
        IReadOnlyList<ReservationResponse>>> GetByOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return Ok(await reservationService.GetByOrderAsync(
            orderId,
            cancellationToken));
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<ReservationResponse>> Confirm(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await reservationService.ConfirmAsync(
            id,
            cancellationToken));
    }

    [HttpPost("{id:guid}/release")]
    public async Task<ActionResult<ReservationResponse>> Release(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await reservationService.ReleaseAsync(
            id,
            cancellationToken));
    }
}