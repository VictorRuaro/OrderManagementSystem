
using System.Collections.Concurrent;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;

namespace Catalog.Infrastructure.Repositories;

public sealed class InMemoryProductRepository
    : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product>
        _products = new();

    public Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_products.TryAdd(product.Id, product))
        {
            throw new InvalidOperationException(
                "El producto ya existe.");
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Product> products =
            _products.Values.ToList();

        return Task.FromResult(products);
    }

    public Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Product? product =
            _products.Values.Where(w => w.Id == id).FirstOrDefault();

        return Task.FromResult(product);
    }
}
