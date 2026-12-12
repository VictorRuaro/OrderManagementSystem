
using Catalog.Application.DTOs;
using Catalog.Application.Exceptions;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;

namespace Catalog.Application.Services;

public sealed class ProductService(
    IProductRepository repository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(
            request.CategoryId,
            cancellationToken);

        var product = new Product(
            request.CategoryId,
            request.Name,
            request.SKU,
            request.Description,
            request.Price);

        await repository.AddAsync(
            product,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToResponse(product);
    }

    public async Task<ProductResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(
            id,
            cancellationToken);

        return MapToResponse(product);
    }

    public Task<PagedResult<ProductResponse>> GetPagedAsync(
        int page,
        int pageSize,
        Guid? categoryId,
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || page > 100_000)
        {
            throw new ArgumentException(
                "La página debe estar entre 1 y 100,000.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException(
                "El tamaño de página debe estar entre 1 y 100.");
        }

        if (minPrice > maxPrice && maxPrice != null)
        {
            throw new ArgumentException(
                "El precio mínimo no puede ser mayor que el precio máximo.");
        }

        return repository.GetPagedAsync(
            page,
            pageSize,
            categoryId,
            search,
            minPrice,
            maxPrice,
            cancellationToken);
    }

    public async Task<ProductResponse> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(
            id,
            cancellationToken);

        await EnsureCategoryExistsAsync(
            request.CategoryId,
            cancellationToken);

        product.Update(
            request.CategoryId,
            request.Name,
            request.Description,
            request.Price);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToResponse(product);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(
            id,
            cancellationToken);

        if (!product.IsActive)
            return;

        product.Deactivate();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetRequiredProductAsync(
            id,
            cancellationToken);

        if (product.IsActive)
            return;

        product.Activate();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<Product> GetRequiredProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException(
                $"No se encontró el producto {id}.");
    }

    private async Task EnsureCategoryExistsAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        if (!await categoryRepository.ExistsAsync(
                categoryId,
                cancellationToken))
        {
            throw new NotFoundException(
                $"No se encontró la categoría {categoryId}.");
        }
    }

    private static ProductResponse MapToResponse(
        Product product)
    {
        return new ProductResponse(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Description,
            product.SKU,
            product.Price,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }

    public async Task<PagedResult<ProductResponse>> GetByPriceRangeAsync(
        int page, 
        int pageSize, 
        decimal? minPrice, 
        decimal? maxPrice, 
        CancellationToken cancellationToken)
    {

        if (minPrice > maxPrice && maxPrice != null)
        {
            throw new ArgumentException(
                "El precio mínimo no puede ser mayor que el precio máximo.");
        }

        return await repository.GetByPriceRangeAsync(
            page,
            pageSize,
            minPrice,
            maxPrice,
            cancellationToken);
    }
}
