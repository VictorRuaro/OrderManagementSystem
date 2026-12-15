

using Inventory.Domain.Enums;

namespace Inventory.Domain.Entities;
public class StockMovement
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid OperationId { get; private set; }
    public MovementType MovementType { get; private set; }

    public int Quantity { get; private set; }

    public int PreviousOnHand { get; private set; }
    public int NewOnHand { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public string Reason { get; private set; } = string.Empty;

    private StockMovement()
    {
    }

    public StockMovement(Guid productId, Guid operationId, MovementType movementType, int quantity, int previousOnHand, int newOnHand, string reason)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        OperationId = operationId;
        MovementType = movementType;
        Quantity = quantity;
        PreviousOnHand = previousOnHand;
        NewOnHand = newOnHand;
        CreatedAtUtc = DateTime.UtcNow;
        Reason = reason;
    }


}

