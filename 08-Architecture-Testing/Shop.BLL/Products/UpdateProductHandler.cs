namespace Shop.BLL;

public record UpdateProductCommand(int Id, SaveProductDto Input)
    : IRequest;

public class UpdateProductHandler(AppDbContext db)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(
        UpdateProductCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var input = request.Input;
        var row = await db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено товар з таким номером.");
        var category = await db.Categories.FindAsync([input.CategoryId], ct)
            ?? throw new NotFoundException($"Категорію {input.CategoryId} не знайдено.");
        if (await db.Products.AnyAsync(x => x.Sku == input.Sku && x.Id != id, ct))
            throw new ConflictException($"Товар з артикулом {input.Sku} уже існує.");
        row.CategoryId = input.CategoryId;
        row.Sku = input.Sku;
        row.Price = input.Price;
        row.Stock = input.Stock;
        row.IsActive = input.IsActive;
        row.Name = input.Name;
        row.Description = input.Description;
        await db.SaveChangesAsync(ct);
    }
}
