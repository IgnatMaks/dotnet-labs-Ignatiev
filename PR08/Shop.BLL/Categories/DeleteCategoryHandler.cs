namespace Shop.BLL;

public record DeleteCategoryCommand(int Id)
    : IRequest;

public class DeleteCategoryHandler(AppDbContext db)
    : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(
        DeleteCategoryCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var row = await db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено категорію з таким номером.");
        if (await db.Products.AnyAsync(x => x.CategoryId == id, ct))
            throw new ConflictException("Запис використовується.");
        db.Categories.Remove(row);
        await db.SaveChangesAsync(ct);
    }
}
