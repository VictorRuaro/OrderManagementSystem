namespace Inventory.Application.Exceptions;

public sealed class PersistenceConflictException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);