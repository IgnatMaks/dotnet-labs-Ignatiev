using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/customers")]
public class CustomersController(AppDbContext db) : ControllerBase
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
        var rows = db.Customers.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(c => c.Id) : rows.OrderBy(c => c.Id);
        var result = await sorted.Select(c => new CustomerDto(c.Id, c.FullName,
            c.Phone, c.DeliveryAddress)).ToPagedResultAsync(q, ct);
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
        if (!await db.Customers.AnyAsync(c => c.Id == id, ct))
            throw new NotFoundException($"Клієнта {id} не знайдено.");
        var rows = db.Orders.AsNoTracking().Where(o => o.CustomerId == id);
        if (q.Status.HasValue)
            rows = rows.Where(o => o.Status == q.Status);
        var sorted = q.Desc ? rows.OrderByDescending(o => o.CreatedAt)
            : rows.OrderBy(o => o.CreatedAt);
        var result = await sorted.ThenBy(o => o.Id)
            .Select(o => new OrderListItemDto(o.Id, o.CustomerId, o.Customer.FullName,
                o.CreatedAt, o.Status, o.Items.Count,
                o.Items.Sum(i => i.UnitPrice * i.Quantity)))
            .ToPagedResultAsync(q, ct);
        return Ok(result);
    }
}
