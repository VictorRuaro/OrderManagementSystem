
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Repositories;

public sealed class CategoryRepository(
    CatalogDbContext context)
    : ICategoryRepository
{
    public async Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        await context.Categories.AddAsync(
            category,
            cancellationToken);
    }

    public Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Categories.FirstOrDefaultAsync(
            category => category.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Categories.AnyAsync(
            category => category.Id == id,
            cancellationToken);
    }

    public Task<bool> HasProductsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Products.AnyAsync(
            product => product.CategoryId == id,
            cancellationToken);
    }

    public void Remove(Category category)
    {
        context.Categories.Remove(category);
    }
}
