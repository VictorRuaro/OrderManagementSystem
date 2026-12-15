
using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/stocks")]
public sealed class StocksController(
    StockService stockService)
    : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<StockResponse>> Create(
        CreateStockRequest request,
        CancellationToken cancellationToken)
    {
        var stock = await stockService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { productId = stock.ProductId },
            stock);
    }

    [HttpGet("{productId:guid}")]
    public async Task<ActionResult<StockResponse>> Get(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return Ok(await stockService.GetAsync(
            productId,
            cancellationToken));
    }

    [HttpPost("{productId:guid}/receive")]
    public async Task<ActionResult<StockResponse>> Receive(
        Guid productId,
        ChangeStockRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await stockService.ReceiveAsync(
            productId,
            request.Quantity,
            cancellationToken));
    }

    [HttpPost("{productId:guid}/remove")]
    public async Task<ActionResult<StockResponse>> Remove(
        Guid productId,
        ChangeStockRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await stockService.RemoveAsync(
            productId,
            request.Quantity,
            cancellationToken));
    }
}