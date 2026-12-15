
using Inventory.Application.DTOs;
using Inventory.Application.Exceptions;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Domain.Exceptions;

namespace Inventory.Application.Services;

public sealed class StockService(
    IStockRepository repository,
    IUnitOfWork unitOfWork)
{
    public async Task<StockResponse> CreateAsync(
        CreateStockRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByProductIdAsync(
            request.ProductId,
            cancellationToken);

        if (existing is not null)
        {
            throw new InventoryConflictException(
                "El producto ya tiene un registro de inventario.");
        }

        var stock = new StockItem(
            request.ProductId,
            request.InitialQuantity);

        var stockMovement = new StockMovement(
            request.ProductId,
            Guid.NewGuid(),
            MovementType.Received,
            request.InitialQuantity,
            0,
            request.InitialQuantity,
            "Ingreso inicial");

        await repository.AddAsync(
            stock,
            cancellationToken);

        //await repository.AddAsync(
        //    stockMovement,
        //    cancellationToken);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(stock);
    }

    public async Task<StockResponse> GetAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var stock = await GetRequiredAsync(
            productId,
            cancellationToken);

        return Map(stock);
    }

    public async Task<StockResponse> ReceiveAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var stock = await GetRequiredAsync(
            productId,
            cancellationToken);

        stock.Receive(quantity);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(stock);
    }

    public async Task<StockResponse> RemoveAsync(
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var stock = await GetRequiredAsync(
            productId,
            cancellationToken);

        stock.Remove(quantity);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(stock);
    }

    private async Task<StockItem> GetRequiredAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return await repository.GetByProductIdAsync(
            productId,
            cancellationToken)
            ?? throw new NotFoundException(
                $"No existe inventario para {productId}.");
    }

    private static StockResponse Map(StockItem stock)
    {
        return new StockResponse(
            stock.ProductId,
            stock.OnHandQuantity,
            stock.ReservedQuantity,
            stock.AvailableQuantity,
            stock.CreatedAtUtc,
            stock.UpdatedAtUtc);
    }
}