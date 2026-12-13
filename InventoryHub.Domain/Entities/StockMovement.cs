
using InventoryHub.Domain.Enums;

namespace InventoryHub.Domain.Entities;

public class StockMovement
{
    private StockMovement() { }

    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public StockMovementType MovementType { get; private set; }

    // Always store a positive quantity.
    public int Quantity { get; private set; }

    public Guid? ReferenceId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public static StockMovement Create(
        Guid productId,
        StockMovementType movementType,
        int quantity,
        Guid? referenceId = null)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            MovementType = movementType,
            Quantity = quantity,
            ReferenceId = referenceId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
