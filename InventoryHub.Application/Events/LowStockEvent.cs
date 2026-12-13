
namespace InventoryHub.Application.Events;

public class LowStockEvent
{
    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int AvailableQuantity { get; set; }

    public int ReorderLevel { get; set; }

    public DateTime OccurredAt { get; set; }
}
