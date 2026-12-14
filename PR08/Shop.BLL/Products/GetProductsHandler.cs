namespace Shop.BLL;

public record GetProductsQuery(ProductQuery Q)
    : IRequest<PagedResult<ProductListItemDto>>;

public class GetProductsHandler(AppDbContext db)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductListItemDto>>
{
    public async Task<PagedResult<ProductListItemDto>> Handle(
        GetProductsQuery request, CancellationToken ct)
    {
        var q = request.Q;
        var rows = db.Products.AsNoTracking();
        if (q.CategoryId.HasValue)
            rows = rows.Where(p => p.CategoryId == q.CategoryId);
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim().ToLowerInvariant();
            rows = rows.Where(p => p.Name.ToLower().Contains(term)
                || p.Sku.ToLower().Contains(term));
        }
        var sorted = (q.SortBy, q.Desc) switch
        {
            ("price", true) => rows.OrderByDescending(p => p.Price),
            ("price", false) => rows.OrderBy(p => p.Price),
            (_, true) => rows.OrderByDescending(p => p.Name),
            _ => rows.OrderBy(p => p.Name)
        };
        return await sorted.ThenBy(p => p.Id)
            .Select(p => new ProductListItemDto(p.Id, p.Category.Name, p.Sku,
                p.Name, p.Price, p.Stock)).ToPagedResultAsync(q, ct);
    }
}
