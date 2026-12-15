using Inventory.Domain.Entities;

namespace Inventory.Application.Interfaces;

public interface IStockRepository
{
    Task<StockItem?> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        StockItem stockItem,
        CancellationToken cancellationToken = default);
}