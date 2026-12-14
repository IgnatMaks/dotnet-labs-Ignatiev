namespace Shop.BLL;

public static class OrderAccess
{
    public static async Task<Order> FindOrderAsync(
        AppDbContext db, ICurrentUser actor, int id, CancellationToken ct)
    {
        var order = await db.Orders.Include(o => o.Customer)
            .SingleOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new NotFoundException($"Замовлення {id} не знайдено.");
        if (actor.Role == RoleNames.Customer && order.Customer.UserId != actor.Id)
            throw new ForbiddenException("Замовлення належить іншому покупцю.");
        return order;
    }

    public static void RequireNew(Order order)
    {
        if (order.Status != OrderStatus.New)
            throw new ConflictException(
                $"Замовлення {order.Id} має статус {order.Status}. Змінювати можна лише New.");
    }
}
