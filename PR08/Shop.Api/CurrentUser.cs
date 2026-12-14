namespace Shop.Api;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int Id => int.Parse(accessor.HttpContext!.User.FindFirst("sub")!.Value);
    public string Role => accessor.HttpContext!.User.FindFirst("role")!.Value;
}
