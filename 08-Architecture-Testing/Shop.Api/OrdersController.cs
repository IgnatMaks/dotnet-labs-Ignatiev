using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/orders")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType<PagedResult<OrderListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetOrders(
        [FromQuery] OrderQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetOrdersQuery(q, false), ct);
        return Ok(result);
    }

    [HttpGet("/api/me/orders")]
    [Authorize]
    [ProducesResponseType<PagedResult<OrderListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetMyOrders(
        [FromQuery] OrderQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetOrdersQuery(q, true), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType<OrderDetailsDto>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<OrderDetailsDto>> GetOrderById(
        int id, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetOrderByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType<OrderDetailsDto>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<OrderDetailsDto>> CreateOrder(
        CreateOrderDto input, CancellationToken ct)
    {
        var result = await mediator.Send(
            new CreateOrderCommand(input), ct);
        return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
    }

    [HttpPost("{id:int}/items")]
    [Authorize]
    [ProducesResponseType<OrderItemDto>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    [ProducesResponseType<ProblemDetails>(422)]
    public async Task<ActionResult<OrderItemDto>> AddOrderItem(
        int id, AddOrderItemDto input, CancellationToken ct)
    {
        var result = await mediator.Send(
            new AddOrderItemCommand(id, input), ct);
        return CreatedAtAction(nameof(GetOrderById), new { id }, result);
    }

    [HttpPut("{id:int}/items/{lineId:int}")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    [ProducesResponseType<ProblemDetails>(422)]
    public async Task<IActionResult> UpdateOrderItem(
        int id, int lineId, UpdateOrderItemDto input, CancellationToken ct)
    {
        await mediator.Send(
            new UpdateOrderItemCommand(id, lineId, input), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}/items/{lineId:int}")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> RemoveOrderItem(
        int id, int lineId, CancellationToken ct)
    {
        await mediator.Send(
            new RemoveOrderItemCommand(id, lineId), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/confirm")]
    [Authorize(Policy = "StaffOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    [ProducesResponseType<ProblemDetails>(422)]
    public async Task<IActionResult> ConfirmOrder(
        int id, CancellationToken ct)
    {
        await mediator.Send(
            new ConfirmOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/ship")]
    [Authorize(Policy = "StaffOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> ShipOrder(
        int id, CancellationToken ct)
    {
        await mediator.Send(
            new ShipOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    [Authorize]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> CancelOrder(
        int id, CancellationToken ct)
    {
        await mediator.Send(
            new CancelOrderCommand(id), ct);
        return NoContent();
    }
}
