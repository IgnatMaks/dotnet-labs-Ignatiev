namespace Shop.BLL;

public record GetOrderByIdQuery(int Id)
    : IRequest<OrderDetailsDto>;

public class GetOrderByIdHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<GetOrderByIdQuery, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(
        GetOrderByIdQuery request, CancellationToken ct)
    {
        var id = request.Id;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        var items = await db.OrderItems.AsNoTracking().Where(i => i.OrderId == id)
            .OrderBy(i => i.Id).Select(i => new OrderItemDto(i.Id, i.ProductId,
                i.Product.Name, i.Quantity, i.UnitPrice)).ToListAsync(ct);
        return new OrderDetailsDto(order.Id, order.CustomerId, order.Customer.FullName,
            order.CreatedAt, order.Status, items);
    }
}
