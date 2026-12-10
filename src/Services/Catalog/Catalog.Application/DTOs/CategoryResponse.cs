namespace Catalog.Application.DTOs;

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAtUtc);