namespace Shop.BLL;

public interface ICurrentUser
{
    int Id { get; }
    string Role { get; }
}
