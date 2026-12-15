
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public sealed class StockRepository(
    InventoryDbContext context)
    : IStockRepository
{
    public Task<StockItem?> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return context.StockItems
            .FirstOrDefaultAsync(
                stock => stock.ProductId == productId,
                cancellationToken);
    }

    public async Task AddAsync(
        StockItem stockItem,
        CancellationToken cancellationToken = default)
    {
        await context.StockItems.AddAsync(
            stockItem,
            cancellationToken);
    }
}
