namespace Shop.BLL;

public record ConfirmOrderCommand(int Id)
    : IRequest;

public class ConfirmOrderHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<ConfirmOrderCommand>
{
    public async Task Handle(
        ConfirmOrderCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        if (order.Status != OrderStatus.New)
            throw new ConflictException(
                $"Перехід {order.Status} → Confirmed для замовлення {id} заборонено.");
        var items = await db.OrderItems.Include(i => i.Product)
            .Where(i => i.OrderId == id).ToListAsync(ct);
        if (items.Count == 0)
            throw new BusinessRuleException($"Замовлення {id} порожнє.");
        foreach (var line in items)
        {
            if (line.Quantity > line.Product.Stock)
                throw new BusinessRuleException(
                    $"Залишок «{line.Product.Name}» — {line.Product.Stock}, потрібно {line.Quantity}.");
        }
        foreach (var line in items)
            line.Product.Stock -= line.Quantity;
        order.Status = OrderStatus.Confirmed;
        await db.SaveChangesAsync(ct);
    }
}
