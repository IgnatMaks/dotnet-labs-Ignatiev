using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/users")]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("/api/me")]
    [Authorize]
    [ProducesResponseType<MeDto>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<MeDto>> GetMe(
        CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Id == UserId, ct)
            ?? throw new NotFoundException("Користувача не знайдено.");
        var customer = await db.Customers.AsNoTracking()
            .SingleOrDefaultAsync(c => c.UserId == user.Id, ct);
        var result = new MeDto(user.Id, user.Email, user.Role.Name,
            customer?.Id, customer?.FullName);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType<PagedResult<UserListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<UserListItemDto>>> GetUsers(
        [FromQuery] PageQuery q, CancellationToken ct)
    {
        var rows = db.Users.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(u => u.Id) : rows.OrderBy(u => u.Id);
        var result = await sorted.Select(u => new UserListItemDto(u.Id, u.Email,
            u.Role.Name, u.IsActive, u.CreatedAt)).ToPagedResultAsync(q, ct);
        return Ok(result);
    }

    [HttpPut("{id:int}/role")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> ChangeUserRole(
        int id, ChangeRoleDto input, CancellationToken ct)
    {
        var user = await db.Users.FindAsync([id], ct)
            ?? throw new NotFoundException($"Користувача {id} не знайдено.");
        if (id == UserId && input.Role != RoleNames.Admin)
            throw new ConflictException("Не можна зняти із себе роль Admin.");
        user.Role = await db.Roles.SingleAsync(r => r.Name == input.Role, ct);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private int UserId => int.Parse(User.FindFirst("sub")!.Value);
}
