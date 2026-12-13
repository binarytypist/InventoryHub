
using InventoryHub.Application.Orders;
using Microsoft.AspNetCore.Mvc;

namespace InventoryHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // POST: api/Orders
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.CreateOrderAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetOrderById),
            new { id = order.Id },
            order);
    }

    // GET: api/Orders
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrders(
        CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrdersAsync(
            cancellationToken);

        return Ok(orders);
    }

    // GET: api/Orders/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetOrderById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderByIdAsync(
            id,
            cancellationToken);

        if (order is null)
            return NotFound();

        return Ok(order);
    }

    // POST: api/Orders/{id}/cancel
[HttpPost("{id:guid}/cancel")]
public async Task<ActionResult<OrderResponse>> CancelOrder(
    Guid id,
    CancellationToken cancellationToken)
{
    var order = await _orderService.CancelOrderAsync(
        id,
        cancellationToken);

    if (order is null)
        return NotFound();

    return Ok(order);
}
}
