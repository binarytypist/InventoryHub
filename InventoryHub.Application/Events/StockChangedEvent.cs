namespace InventoryHub.Application.Events;

public class StockChangedEvent
{
    public Guid ProductId { get; set; }

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int AvailableQuantity { get; set; }

    public DateTime OccurredAt { get; set; }
}