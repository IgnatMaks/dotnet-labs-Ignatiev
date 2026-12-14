namespace Shop.BLL;

public record GetCategoryProductsQuery(int Id, PageQuery Q)
    : IRequest<PagedResult<ProductListItemDto>>;

public class GetCategoryProductsHandler(AppDbContext db)
    : IRequestHandler<GetCategoryProductsQuery, PagedResult<ProductListItemDto>>
{
    public async Task<PagedResult<ProductListItemDto>> Handle(
        GetCategoryProductsQuery request, CancellationToken ct)
    {
        var id = request.Id;
        var q = request.Q;
        if (!await db.Categories.AnyAsync(c => c.Id == id, ct))
            throw new NotFoundException($"Категорію {id} не знайдено.");
        var rows = db.Products.AsNoTracking().Where(p => p.CategoryId == id);
        var sorted = q.Desc ? rows.OrderByDescending(p => p.Price)
            : rows.OrderBy(p => p.Price);
        return await sorted.ThenBy(p => p.Id)
            .Select(p => new ProductListItemDto(p.Id, p.Category.Name, p.Sku,
                p.Name, p.Price, p.Stock)).ToPagedResultAsync(q, ct);
    }
}
