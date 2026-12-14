using System.ComponentModel.DataAnnotations;

namespace Shop.Api;

public record CategoryDto(int Id, string Name, string? Description);
public record SaveCategoryDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(500)] string? Description);
public record SaveProductDto(
    [Range(1, int.MaxValue)] int CategoryId,
    [Required, RegularExpression("^[A-Z0-9-]{3,20}$")] string Sku,
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        MinimumIsExclusive = true)] decimal Price,
    [Range(0, int.MaxValue)] int Stock, bool IsActive = true);
public record ProductListItemDto(int Id, string Category, string Sku,
    string Name, decimal Price, int Stock);
public record ProductDetailsDto(int Id, int CategoryId, string Category,
    string Sku, string Name, string? Description, decimal Price,
    int Stock, bool IsActive);

public class ProductQuery : PageQuery
{
    public int? CategoryId { get; set; }
    public string? Search { get; set; }
    [RegularExpression("^(name|price)$")]
    public string SortBy { get; set; } = "name";
}

public class OrderQuery : PageQuery
{
    public int? CustomerId { get; set; }
    public OrderStatus? Status { get; set; }
}

public record CreateOrderDto(int? CustomerId);
public record AddOrderItemDto(
    [Range(1, int.MaxValue)] int ProductId, [Range(1, 100)] int Quantity);
public record UpdateOrderItemDto([Range(1, 100)] int Quantity);
public record OrderItemDto(int Id, int ProductId, string Product,
    int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}
public record OrderListItemDto(int Id, int CustomerId, string Customer,
    DateTime CreatedAt, OrderStatus Status, int ItemCount, decimal Total);
public record OrderDetailsDto(int Id, int CustomerId, string Customer,
    DateTime CreatedAt, OrderStatus Status, List<OrderItemDto> Items)
{
    public decimal Total => Items.Sum(i => i.Total);
}

// Accounts
public record CustomerDto(int Id, string FullName, string Phone,
    string DeliveryAddress);
public record UserListItemDto(int Id, string Email, string Role,
    bool IsActive, DateTime CreatedAt);
public record MeDto(int Id, string Email, string Role, int? CustomerId,
    string? FullName);
public record ChangeRoleDto(
    [Required, RegularExpression("^(Admin|Staff|Customer)$")] string Role);
public record RegisterDto(
    [Required, EmailAddress, MaxLength(100)] string Email,
    [Required, MinLength(8), MaxLength(256)] string Password,
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Required, RegularExpression(@"^\+380\d{9}$")] string Phone,
    [Required, StringLength(200, MinimumLength = 5)] string DeliveryAddress);
public record LoginDto([Required, EmailAddress] string Email,
    [Required] string Password);
public record TokenDto(string AccessToken, DateTime ExpiresAt);
