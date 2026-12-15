namespace Inventory.Domain.Exceptions;

public sealed class InsufficientStockException(
    int requested,
    int available)
    : InventoryConflictException(
        $"Inventario insuficiente. " +
        $"Solicitado: {requested}. " +
        $"Disponible: {available}.")
{
    public int Requested { get; } = requested;

    public int Available { get; } = available;
}