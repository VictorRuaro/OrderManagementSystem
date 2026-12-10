
using Catalog.Application.DTOs;
using Catalog.Application.Exceptions;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;

namespace Catalog.Application.Services;

public sealed class CategoryService(
    ICategoryRepository repository,
    IUnitOfWork unitOfWork)
{
    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = new Category(
            request.Name,
            request.Description);

        await repository.AddAsync(
            category,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(category);
    }

    public async Task<IReadOnlyList<CategoryResponse>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        var categories = await repository.GetAllAsync(
            cancellationToken);

        return categories.Select(Map).ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Map(await GetRequiredAsync(
            id,
            cancellationToken));
    }

    public async Task<CategoryResponse> UpdateAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await GetRequiredAsync(
            id,
            cancellationToken);

        category.Update(
            request.Name,
            request.Description);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Map(category);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var category = await GetRequiredAsync(
            id,
            cancellationToken);

        if (await repository.HasProductsAsync(
                id,
                cancellationToken))
        {
            throw new ConflictException(
                "No se puede eliminar una categoría con productos.");
        }

        repository.Remove(category);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<Category> GetRequiredAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException(
                $"No se encontró la categoría {id}.");
    }

    private static CategoryResponse Map(Category category)
    {
        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Description,
            category.CreatedAtUtc);
    }
}