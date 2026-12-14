using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Shop.Api;

[ApiController, AllowAnonymous, Route("api/auth")]
public class AuthController(AppDbContext db, IPasswordHasher<User> hasher,
    TokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<MeDto>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<MeDto>> Register(RegisterDto input,
        CancellationToken ct)
    {
        string email = input.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("Цю адресу вже зареєстровано.");
        var user = new User
        {
            Email = email, CreatedAt = DateTime.UtcNow,
            Role = await db.Roles.SingleAsync(r => r.Name == RoleNames.Customer, ct)
        };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        var profile = new Customer
        {
            User = user, FullName = input.FullName.Trim(),
            Phone = input.Phone, DeliveryAddress = input.DeliveryAddress.Trim()
        };
        db.Customers.Add(profile);
        await db.SaveChangesAsync(ct);
        return Created("/api/me", new MeDto(user.Id, user.Email,
            user.Role.Name, profile.Id, profile.FullName));
    }

    [HttpPost("login")]
    [ProducesResponseType<TokenDto>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto input,
        CancellationToken ct)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var user = await db.Users.Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Email == email, ct);
        if (user is null || !user.IsActive ||
            hasher.VerifyHashedPassword(user, user.PasswordHash,
                input.Password) == PasswordVerificationResult.Failed)
            return Problem(statusCode: 401, detail: "Неправильна адреса або пароль.");
        return Ok(tokens.Issue(user));
    }
}
