namespace InventoryHub.Application.DTOs.Inventory;

public class StockMovementResponse
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public Guid? ReferenceId { get; set; }

    public DateTime CreatedAt { get; set; }
}