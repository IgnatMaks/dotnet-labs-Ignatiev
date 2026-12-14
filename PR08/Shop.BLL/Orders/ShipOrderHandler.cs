namespace Shop.BLL;

public record ShipOrderCommand(int Id)
    : IRequest;

public class ShipOrderHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<ShipOrderCommand>
{
    public async Task Handle(
        ShipOrderCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        if (order.Status != OrderStatus.Confirmed)
            throw new ConflictException(
                $"Перехід {order.Status} → Shipped для замовлення {id} заборонено.");
        order.Status = OrderStatus.Shipped;
        await db.SaveChangesAsync(ct);
    }
}
