namespace Shop.BLL;

public record GetMeQuery()
    : IRequest<MeDto>;

public class GetMeHandler(AppDbContext db, ICurrentUser actor)
    : IRequestHandler<GetMeQuery, MeDto>
{
    public async Task<MeDto> Handle(
        GetMeQuery request, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Id == actor.Id, ct)
            ?? throw new NotFoundException("Користувача не знайдено.");
        var customer = await db.Customers.AsNoTracking()
            .SingleOrDefaultAsync(c => c.UserId == user.Id, ct);
        return new MeDto(user.Id, user.Email, user.Role.Name,
            customer?.Id, customer?.FullName);
    }
}
