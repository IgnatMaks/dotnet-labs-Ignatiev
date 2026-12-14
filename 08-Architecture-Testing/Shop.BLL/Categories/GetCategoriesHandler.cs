namespace Shop.BLL;

public record GetCategoriesQuery(PageQuery Q)
    : IRequest<PagedResult<CategoryDto>>;

public class GetCategoriesHandler(AppDbContext db)
    : IRequestHandler<GetCategoriesQuery, PagedResult<CategoryDto>>
{
    public async Task<PagedResult<CategoryDto>> Handle(
        GetCategoriesQuery request, CancellationToken ct)
    {
        var q = request.Q;
        var rows = db.Categories.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(c => c.Name)
            : rows.OrderBy(c => c.Name);
        return await sorted.Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToPagedResultAsync(q, ct);
    }
}
