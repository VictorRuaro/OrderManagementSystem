namespace Inventory.Domain.Exceptions;

public class InventoryConflictException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);