
namespace Inventory.Application.DTOs;

public sealed record CreateStockRequest(
    Guid ProductId,
    int InitialQuantity);

public sealed record ChangeStockRequest(
    int Quantity);

public sealed record StockResponse(
    Guid ProductId,
    int OnHandQuantity,
    int ReservedQuantity,
    int AvailableQuantity,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);