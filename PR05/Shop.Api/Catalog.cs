namespace Shop.Api;

public record CategoryDto(int Id, string Name, string? Description);
public record SaveCategoryDto(string Name, string? Description);
public record ProductDto(int Id, int CategoryId, string Sku, string Name,
    string? Description, decimal Price, int Stock, bool IsActive);
public record SaveProductDto(int CategoryId, string Sku, string Name,
    string? Description, decimal Price, int Stock, bool IsActive = true);

public static class Catalog
{
    public static CategoryDto ToDto(this Category c) =>
        new(c.Id, c.Name, c.Description);

    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.CategoryId, p.Sku, p.Name, p.Description,
            p.Price, p.Stock, p.IsActive);

    public static void Apply(this Product p, SaveProductDto input)
    {
        p.CategoryId = input.CategoryId;
        p.Sku = input.Sku;
        p.Name = input.Name;
        p.Description = input.Description;
        p.Price = input.Price;
        p.Stock = input.Stock;
        p.IsActive = input.IsActive;
    }
}
