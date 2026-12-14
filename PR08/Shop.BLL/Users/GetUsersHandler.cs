namespace Shop.BLL;

public record GetUsersQuery(PageQuery Q)
    : IRequest<PagedResult<UserListItemDto>>;

public class GetUsersHandler(AppDbContext db)
    : IRequestHandler<GetUsersQuery, PagedResult<UserListItemDto>>
{
    public async Task<PagedResult<UserListItemDto>> Handle(
        GetUsersQuery request, CancellationToken ct)
    {
        var q = request.Q;
        var rows = db.Users.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(u => u.Id) : rows.OrderBy(u => u.Id);
        return await sorted.Select(u => new UserListItemDto(u.Id, u.Email,
            u.Role.Name, u.IsActive, u.CreatedAt)).ToPagedResultAsync(q, ct);
    }
}
