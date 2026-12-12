namespace Catalog.Application.DTOs;

public sealed record CreateProductRequest(
    Guid CategoryId,
    string Name,
    string? Description,
    string SKU,
    decimal Price);