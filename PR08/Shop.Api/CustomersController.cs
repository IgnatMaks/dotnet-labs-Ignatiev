using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/customers")]
public class CustomersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "StaffOnly")]
    [ProducesResponseType<PagedResult<CustomerDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<CustomerDto>>> GetCustomers(
        [FromQuery] PageQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetCustomersQuery(q), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}/orders")]
    [Authorize(Policy = "StaffOnly")]
    [ProducesResponseType<PagedResult<OrderListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetCustomerOrders(
        int id, [FromQuery] OrderQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetCustomerOrdersQuery(id, q), ct);
        return Ok(result);
    }
}
