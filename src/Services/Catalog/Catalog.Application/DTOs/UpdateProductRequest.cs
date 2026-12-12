namespace Catalog.Application.DTOs;

public sealed record UpdateProductRequest(
    Guid CategoryId,
    string Name,
    string? Description,
    string SKU,
    decimal Price);