
using Catalog.Application.DTOs;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Repositories;

public sealed class ProductRepository(
    CatalogDbContext context)
    : IProductRepository
{
    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(
            product,
            cancellationToken);
    }

    public Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Products
            .FirstOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public async Task<PagedResult<ProductResponse>>
        GetByPriceRangeAsync(
        int page, 
        int pageSize, 
        decimal? minPrice,
        decimal? maxPrice, 
        CancellationToken cancellationToken = default)
    {
        var query = context.Products
            .AsNoTracking()
            .Where(product => product.IsActive);

        if ( minPrice is not null)
        {
            query = query.Where(w=> w.Price >= minPrice);
        }

        if ( maxPrice is not null)
        {
            query = query.Where(w=> w.Price <= maxPrice);
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var products = await query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new ProductResponse(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.SKU,
                product.Price,
                product.IsActive,
                product.CreatedAtUtc,
                product.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductResponse>(
            products,
            page,
            pageSize,
            totalCount);

    }

    public async Task<PagedResult<ProductResponse>>
        GetPagedAsync(
            int page,
            int pageSize,
            Guid? categoryId,
            string? search,
            decimal? minPrice,
            decimal? maxPrice,
            CancellationToken cancellationToken = default)
    {
        var query = context.Products
            .AsNoTracking()
            .Where(product => product.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(
                product =>
                    product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(
                product => product.Name.Contains(term) || product.SKU.Contains(term));
        }

        if (minPrice is not null)
        {
            query = query.Where(product => product.Price >= minPrice);
        }

        if (maxPrice is not null)
        {
            query = query.Where(product => product.Price <= maxPrice);
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var products = await query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new ProductResponse(
                product.Id,
                product.CategoryId,
                product.Name,
                product.Description,
                product.SKU,
                product.Price,
                product.IsActive,
                product.CreatedAtUtc,
                product.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductResponse>(
            products,
            page,
            pageSize,
            totalCount);
    }
}