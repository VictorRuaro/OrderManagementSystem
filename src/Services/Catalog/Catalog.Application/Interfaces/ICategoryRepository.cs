
using Catalog.Domain.Entities;

namespace Catalog.Application.Interfaces;

public interface ICategoryRepository
{
    Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> HasProductsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    void Remove(Category category);
}