
using InventoryHub.Application.DTOs.Inventory;
using InventoryHub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryHub.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // POST: api/inventory/{productId}/increase
    [HttpPost("{productId:guid}/increase")]
    public async Task<IActionResult> IncreaseStock(
        Guid productId,
        [FromBody] AdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        await _inventoryService.IncreaseStockAsync(
            productId,
            request,
            cancellationToken);

        return Ok(new
        {
            Message = "Stock increased successfully."
        });
    }

    // POST: api/inventory/{productId}/decrease
    [HttpPost("{productId:guid}/decrease")]
    public async Task<IActionResult> DecreaseStock(
        Guid productId,
        [FromBody] AdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        await _inventoryService.DecreaseStockAsync(
            productId,
            request,
            cancellationToken);

        return Ok(new
        {
            Message = "Stock decreased successfully."
        });
    }

    [HttpGet("{productId:guid}/movements")]
public async Task<IActionResult> GetStockMovements(
    Guid productId,
    CancellationToken cancellationToken)
{
    var movements = await _inventoryService.GetStockMovementsAsync(
        productId,
        cancellationToken);

    return Ok(movements);
}
}
