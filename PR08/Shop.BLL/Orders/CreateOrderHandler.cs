namespace Shop.BLL;

public record CreateOrderCommand(CreateOrderDto Input)
    : IRequest<OrderDetailsDto>;

public class CreateOrderHandler(AppDbContext db, ICurrentUser actor, TimeProvider clock)
    : IRequestHandler<CreateOrderCommand, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(
        CreateOrderCommand request, CancellationToken ct)
    {
        var input = request.Input;
        Customer customer;
        if (actor.Role == RoleNames.Customer)
        {
            customer = await db.Customers.SingleOrDefaultAsync(c => c.UserId == actor.Id, ct)
                ?? throw new ForbiddenException("У користувача відсутній профіль.");
        }
        else
        {
            int customerId = input.CustomerId
                ?? throw new System.ComponentModel.DataAnnotations.ValidationException(
                    "Для працівника поле customerId обов’язкове.");
            customer = await db.Customers.FindAsync([customerId], ct)
                ?? throw new NotFoundException($"Клієнта {customerId} не знайдено.");
        }
        var order = new Order
        {
            Customer = customer, Status = OrderStatus.New,
            CreatedAt = clock.GetUtcNow().UtcDateTime
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return new OrderDetailsDto(order.Id, customer.Id, customer.FullName,
            order.CreatedAt, order.Status, []);
    }
}
