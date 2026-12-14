namespace Shop.BLL;

public record ChangeUserRoleCommand(int Id, ChangeRoleDto Input)
    : IRequest;

public class ChangeUserRoleHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<ChangeUserRoleCommand>
{
    public async Task Handle(
        ChangeUserRoleCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var input = request.Input;
        var user = await db.Users.FindAsync([id], ct)
            ?? throw new NotFoundException($"Користувача {id} не знайдено.");
        if (id == actor.Id && input.Role != RoleNames.Admin)
            throw new ConflictException("Не можна зняти із себе роль Admin.");
        user.Role = await db.Roles.SingleAsync(r => r.Name == input.Role, ct);
        await db.SaveChangesAsync(ct);
    }
}
