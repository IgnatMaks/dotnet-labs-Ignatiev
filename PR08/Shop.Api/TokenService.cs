using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Shop.Api;

public class JwtOptions
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Key { get; set; } = "";
    public int Minutes { get; set; } = 60;
}

public class TokenService(IOptions<JwtOptions> options)
{
    public TokenDto Issue(User user)
    {
        var config = options.Value;
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(config.Minutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Key));
        Claim[] claims =
        [
            new("sub", user.Id.ToString()),
            new("email", user.Email),
            new("role", user.Role.Name)
        ];
        var token = new JwtSecurityToken(config.Issuer, config.Audience,
            claims, now, expires,
            new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
