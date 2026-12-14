using System.ComponentModel.DataAnnotations;

namespace Shop.BLL;

public class PageQuery
{
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 10;
    public bool Desc { get; set; }
}

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public static class Paging
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, PageQuery page, CancellationToken ct)
    {
        int count = await query.CountAsync(ct);
        long offset = (long)(page.Page - 1) * page.PageSize;
        List<T> rows = offset >= count ? [] :
            await query.Skip((int)offset).Take(page.PageSize).ToListAsync(ct);
        return new(rows, count, page.Page, page.PageSize);
    }
}
