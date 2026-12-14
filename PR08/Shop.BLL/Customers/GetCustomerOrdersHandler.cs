namespace Shop.BLL;

public record GetCustomerOrdersQuery(int Id, OrderQuery Q)
    : IRequest<PagedResult<OrderListItemDto>>;

public class GetCustomerOrdersHandler(AppDbContext db)
    : IRequestHandler<GetCustomerOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(
        GetCustomerOrdersQuery request, CancellationToken ct)
    {
        var id = request.Id;
        var q = request.Q;
        if (!await db.Customers.AnyAsync(c => c.Id == id, ct))
            throw new NotFoundException($"Клієнта {id} не знайдено.");
        var rows = db.Orders.AsNoTracking().Where(o => o.CustomerId == id);
        if (q.Status.HasValue)
            rows = rows.Where(o => o.Status == q.Status);
        var sorted = q.Desc ? rows.OrderByDescending(o => o.CreatedAt)
            : rows.OrderBy(o => o.CreatedAt);
        return await sorted.ThenBy(o => o.Id)
            .Select(o => new OrderListItemDto(o.Id, o.CustomerId, o.Customer.FullName,
                o.CreatedAt, o.Status, o.Items.Count,
                o.Items.Sum(i => i.UnitPrice * i.Quantity)))
            .ToPagedResultAsync(q, ct);
    }
}
