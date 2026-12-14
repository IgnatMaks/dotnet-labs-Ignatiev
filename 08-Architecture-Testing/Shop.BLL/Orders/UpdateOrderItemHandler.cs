namespace Shop.BLL;

public record UpdateOrderItemCommand(int Id, int LineId, UpdateOrderItemDto Input)
    : IRequest;

public class UpdateOrderItemHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<UpdateOrderItemCommand>
{
    public async Task Handle(
        UpdateOrderItemCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var lineId = request.LineId;
        var input = request.Input;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        var line = await db.OrderItems.Include(i => i.Product)
            .SingleOrDefaultAsync(i => i.Id == lineId && i.OrderId == id, ct)
            ?? throw new NotFoundException($"Позиції {lineId} у замовленні {id} немає.");
        OrderAccess.RequireNew(order);
        if (input.Quantity > line.Product.Stock)
            throw new BusinessRuleException(
                $"Залишок товару «{line.Product.Name}» — {line.Product.Stock}, запитано {input.Quantity}.");
        line.Quantity = input.Quantity;
        await db.SaveChangesAsync(ct);
    }
}
