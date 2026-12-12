
using Catalog.Application.DTOs;
using Catalog.Domain.Entities;

namespace Catalog.Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<PagedResult<ProductResponse>> GetByPriceRangeAsync(
        int page, 
        int pageSize,
        decimal? minPrice,
        decimal? maxPrice, 
        CancellationToken cancellationToken);
    Task<PagedResult<ProductResponse>> GetPagedAsync(
        int page,
        int pageSize,
        Guid? categoryId,
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        CancellationToken cancellationToken = default);
}
