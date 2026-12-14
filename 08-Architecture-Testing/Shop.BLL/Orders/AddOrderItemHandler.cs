namespace Shop.BLL;

public record AddOrderItemCommand(int Id, AddOrderItemDto Input)
    : IRequest<OrderItemDto>;

public class AddOrderItemHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<AddOrderItemCommand, OrderItemDto>
{
    public async Task<OrderItemDto> Handle(
        AddOrderItemCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var input = request.Input;
        var order = await OrderAccess.FindOrderAsync(db, actor, id, ct);
        OrderAccess.RequireNew(order);
        var product = await db.Products.FindAsync([input.ProductId], ct)
            ?? throw new NotFoundException($"Товар {input.ProductId} не знайдено.");
        if (await db.OrderItems.AnyAsync(i =>
                i.OrderId == id && i.ProductId == product.Id, ct))
            throw new ConflictException("Товар уже є в замовленні. Змініть кількість.");
        if (input.Quantity > product.Stock)
            throw new BusinessRuleException(
                $"Залишок товару «{product.Name}» — {product.Stock}, запитано {input.Quantity}.");
        var line = new OrderItem
        {
            OrderId = id, ProductId = product.Id, Quantity = input.Quantity,
            UnitPrice = product.Price
        };
        db.OrderItems.Add(line);
        await db.SaveChangesAsync(ct);
        return new OrderItemDto(line.Id, product.Id, product.Name,
            line.Quantity, line.UnitPrice);
    }
}
