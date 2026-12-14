namespace Shop.BLL;

public record CreateProductCommand(SaveProductDto Input)
    : IRequest<ProductDetailsDto>;

public class CreateProductHandler(AppDbContext db)
    : IRequestHandler<CreateProductCommand, ProductDetailsDto>
{
    public async Task<ProductDetailsDto> Handle(
        CreateProductCommand request, CancellationToken ct)
    {
        var input = request.Input;
        var category = await db.Categories.FindAsync([input.CategoryId], ct)
            ?? throw new NotFoundException($"Категорію {input.CategoryId} не знайдено.");
        if (await db.Products.AnyAsync(x => x.Sku == input.Sku, ct))
            throw new ConflictException($"Товар з артикулом {input.Sku} уже існує.");
        var row = new Product();
        row.CategoryId = input.CategoryId;
        row.Sku = input.Sku;
        row.Price = input.Price;
        row.Stock = input.Stock;
        row.IsActive = input.IsActive;
        row.Name = input.Name;
        row.Description = input.Description;
        db.Products.Add(row);
        await db.SaveChangesAsync(ct);
        return new ProductDetailsDto(row.Id, row.CategoryId, category.Name,
            row.Sku, row.Name, row.Description, row.Price, row.Stock, row.IsActive);
    }
}
