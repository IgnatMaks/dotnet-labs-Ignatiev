using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/orders")]
public class OrdersController(AppDbContext db) : ControllerBase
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
        var rows = db.Orders.AsNoTracking();
        if (Role == RoleNames.Customer)
            rows = rows.Where(o => o.Customer.UserId == UserId);
        else if (q.CustomerId.HasValue)
            rows = rows.Where(o => o.CustomerId == q.CustomerId);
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

    [HttpGet("/api/me/orders")]
    [Authorize]
    [ProducesResponseType<PagedResult<OrderListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<OrderListItemDto>>> GetMyOrders(
        [FromQuery] OrderQuery q, CancellationToken ct)
    {
        var rows = db.Orders.AsNoTracking().Where(o => o.Customer.UserId == UserId);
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

    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType<OrderDetailsDto>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<OrderDetailsDto>> GetOrderById(
        int id, CancellationToken ct)
    {
        var order = await FindOrderAsync(id, ct);
        var items = await db.OrderItems.AsNoTracking().Where(i => i.OrderId == id)
            .OrderBy(i => i.Id).Select(i => new OrderItemDto(i.Id, i.ProductId,
                i.Product.Name, i.Quantity, i.UnitPrice)).ToListAsync(ct);
        var result = new OrderDetailsDto(order.Id, order.CustomerId, order.Customer.FullName,
            order.CreatedAt, order.Status, items);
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
        Customer customer;
        if (Role == RoleNames.Customer)
        {
            customer = await db.Customers.SingleOrDefaultAsync(c => c.UserId == UserId, ct)
                ?? throw new ForbiddenException("У користувача відсутній профіль.");
        }
        else
        {
            int customerId = input.CustomerId
                ?? throw new System.ComponentModel.DataAnnotations.ValidationException(
                    "Для працівника поле customerId обов’язкове.");
            customer = await db.Customers.FindAsync([customerId], ct)
                ?? throw new NotFoundException($"Клієнта {customerId} не знайдено.");
        }
        var order = new Order
        {
            Customer = customer, Status = OrderStatus.New,
            CreatedAt = DateTime.UtcNow
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        var result = new OrderDetailsDto(order.Id, customer.Id, customer.FullName,
            order.CreatedAt, order.Status, []);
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
    public async Task<ActionResult<OrderItemDto>> AddOrderItem(
        int id, AddOrderItemDto input, CancellationToken ct)
    {
        var order = await FindOrderAsync(id, ct);
        RequireNew(order);
        var product = await db.Products.FindAsync([input.ProductId], ct)
            ?? throw new NotFoundException($"Товар {input.ProductId} не знайдено.");
        if (await db.OrderItems.AnyAsync(i =>
                i.OrderId == id && i.ProductId == product.Id, ct))
            throw new ConflictException("Товар уже є в замовленні. Змініть кількість.");
        var line = new OrderItem
        {
            OrderId = id, ProductId = product.Id, Quantity = input.Quantity,
            UnitPrice = product.Price
        };
        db.OrderItems.Add(line);
        await db.SaveChangesAsync(ct);
        var result = new OrderItemDto(line.Id, product.Id, product.Name,
            line.Quantity, line.UnitPrice);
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
    public async Task<IActionResult> UpdateOrderItem(
        int id, int lineId, UpdateOrderItemDto input, CancellationToken ct)
    {
        var order = await FindOrderAsync(id, ct);
        var line = await db.OrderItems.Include(i => i.Product)
            .SingleOrDefaultAsync(i => i.Id == lineId && i.OrderId == id, ct)
            ?? throw new NotFoundException($"Позиції {lineId} у замовленні {id} немає.");
        RequireNew(order);
        line.Quantity = input.Quantity;
        await db.SaveChangesAsync(ct);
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
        var order = await FindOrderAsync(id, ct);
        var line = await db.OrderItems.Include(i => i.Product)
            .SingleOrDefaultAsync(i => i.Id == lineId && i.OrderId == id, ct)
            ?? throw new NotFoundException($"Позиції {lineId} у замовленні {id} немає.");
        RequireNew(order);
        db.OrderItems.Remove(line);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("{id:int}/confirm")]
    [Authorize(Policy = "StaffOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> ConfirmOrder(
        int id, CancellationToken ct)
    {
        var order = await FindOrderAsync(id, ct);
        if (order.Status != OrderStatus.New)
            throw new ConflictException(
                $"Перехід {order.Status} → Confirmed для замовлення {id} заборонено.");
        order.Status = OrderStatus.Confirmed;
        await db.SaveChangesAsync(ct);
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
        var order = await FindOrderAsync(id, ct);
        if (order.Status != OrderStatus.Confirmed)
            throw new ConflictException(
                $"Перехід {order.Status} → Shipped для замовлення {id} заборонено.");
        order.Status = OrderStatus.Shipped;
        await db.SaveChangesAsync(ct);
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
        var order = await FindOrderAsync(id, ct);
        if (order.Status is not (OrderStatus.New or OrderStatus.Confirmed))
            throw new ConflictException(
                $"Перехід {order.Status} → Cancelled для замовлення {id} заборонено.");
        order.Status = OrderStatus.Cancelled;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Order> FindOrderAsync(int id, CancellationToken ct)
    {
        var order = await db.Orders.Include(o => o.Customer)
            .SingleOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new NotFoundException($"Замовлення {id} не знайдено.");
        if (Role == RoleNames.Customer && order.Customer.UserId != UserId)
            throw new ForbiddenException("Замовлення належить іншому покупцю.");
        return order;
    }

    private static void RequireNew(Order order)
    {
        if (order.Status != OrderStatus.New)
            throw new ConflictException(
                $"Замовлення {order.Id} має статус {order.Status}. Змінювати можна лише New.");
    }
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);
    private string Role => User.FindFirst("role")!.Value;
}
