namespace Shop.BLL;

public record DeleteProductCommand(int Id)
    : IRequest;

public class DeleteProductHandler(AppDbContext db)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var row = await db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено товар з таким номером.");
        if (await db.OrderItems.AnyAsync(x => x.ProductId == id, ct))
            throw new ConflictException("Запис використовується.");
        db.Products.Remove(row);
        await db.SaveChangesAsync(ct);
    }
}
