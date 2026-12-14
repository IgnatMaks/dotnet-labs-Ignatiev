namespace Shop.BLL;

public record GetCustomersQuery(PageQuery Q)
    : IRequest<PagedResult<CustomerDto>>;

public class GetCustomersHandler(AppDbContext db)
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    public async Task<PagedResult<CustomerDto>> Handle(
        GetCustomersQuery request, CancellationToken ct)
    {
        var q = request.Q;
        var rows = db.Customers.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(c => c.Id) : rows.OrderBy(c => c.Id);
        return await sorted.Select(c => new CustomerDto(c.Id, c.FullName,
            c.Phone, c.DeliveryAddress)).ToPagedResultAsync(q, ct);
    }
}
