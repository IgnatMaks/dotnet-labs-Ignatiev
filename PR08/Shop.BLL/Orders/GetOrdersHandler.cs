namespace Shop.BLL;

public record GetOrdersQuery(OrderQuery Q, bool OnlyMine)
    : IRequest<PagedResult<OrderListItemDto>>;

public class GetOrdersHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<GetOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(
        GetOrdersQuery request, CancellationToken ct)
    {
        var q = request.Q;
        var onlyMine = request.OnlyMine;
        var rows = db.Orders.AsNoTracking();
        if (onlyMine || actor.Role == RoleNames.Customer)
            rows = rows.Where(o => o.Customer.UserId == actor.Id);
        else if (q.CustomerId.HasValue)
            rows = rows.Where(o => o.CustomerId == q.CustomerId);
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
