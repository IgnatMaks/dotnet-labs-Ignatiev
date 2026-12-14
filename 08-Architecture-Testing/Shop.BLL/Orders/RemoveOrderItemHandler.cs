namespace Shop.BLL;

public record RemoveOrderItemCommand(int Id, int LineId)
    : IRequest;

public class RemoveOrderItemHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<RemoveOrderItemCommand>
{
    public async Task Handle(
        RemoveOrderItemCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var lineId = request.LineId;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        var line = await db.OrderItems.Include(i => i.Product)
            .SingleOrDefaultAsync(i => i.Id == lineId && i.OrderId == id, ct)
            ?? throw new NotFoundException($"Позиції {lineId} у замовленні {id} немає.");
        OrderAccess.RequireNew(order);
        db.OrderItems.Remove(line);
        await db.SaveChangesAsync(ct);
    }
}
