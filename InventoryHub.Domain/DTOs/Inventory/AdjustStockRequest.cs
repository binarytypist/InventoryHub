
namespace InventoryHub.Application.DTOs.Inventory;

public class AdjustStockRequest
{
    public int Quantity { get; set; }

    public string? ReferenceId { get; set; }
}
