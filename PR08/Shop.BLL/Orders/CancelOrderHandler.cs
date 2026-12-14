namespace Shop.BLL;

public record CancelOrderCommand(int Id)
    : IRequest;

public class CancelOrderHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<CancelOrderCommand>
{
    public async Task Handle(
        CancelOrderCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        if (order.Status is not (OrderStatus.New or OrderStatus.Confirmed))
            throw new ConflictException(
                $"Перехід {order.Status} → Cancelled для замовлення {id} заборонено.");
        if (order.Status == OrderStatus.Confirmed)
        {
            var items = await db.OrderItems.Include(i => i.Product)
                .Where(i => i.OrderId == id).ToListAsync(ct);
            foreach (var line in items)
                line.Product.Stock += line.Quantity;
        }
        order.Status = OrderStatus.Cancelled;
        await db.SaveChangesAsync(ct);
    }
}
