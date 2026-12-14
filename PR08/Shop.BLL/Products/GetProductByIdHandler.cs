namespace Shop.BLL;

public record GetProductByIdQuery(int Id)
    : IRequest<ProductDetailsDto>;

public class GetProductByIdHandler(AppDbContext db)
    : IRequestHandler<GetProductByIdQuery, ProductDetailsDto>
{
    public async Task<ProductDetailsDto> Handle(
        GetProductByIdQuery request, CancellationToken ct)
    {
        var id = request.Id;
        return await db.Products.AsNoTracking().Where(p => p.Id == id)
            .Select(p => new ProductDetailsDto(p.Id, p.CategoryId, p.Category.Name,
                p.Sku, p.Name, p.Description, p.Price, p.Stock, p.IsActive))
            .SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Товар {id} не знайдено.");
    }
}
