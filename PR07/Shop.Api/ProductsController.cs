using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/products")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<ProductListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetProducts(
        [FromQuery] ProductQuery q, CancellationToken ct)
    {
        var rows = db.Products.AsNoTracking();
        if (q.CategoryId.HasValue)
            rows = rows.Where(p => p.CategoryId == q.CategoryId);
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim().ToLowerInvariant();
            rows = rows.Where(p => p.Name.ToLower().Contains(term)
                || p.Sku.ToLower().Contains(term));
        }
        var sorted = (q.SortBy, q.Desc) switch
        {
            ("price", true) => rows.OrderByDescending(p => p.Price),
            ("price", false) => rows.OrderBy(p => p.Price),
            (_, true) => rows.OrderByDescending(p => p.Name),
            _ => rows.OrderBy(p => p.Name)
        };
        var result = await sorted.ThenBy(p => p.Id)
            .Select(p => new ProductListItemDto(p.Id, p.Category.Name, p.Sku,
                p.Name, p.Price, p.Stock)).ToPagedResultAsync(q, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<ProductDetailsDto>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<ProductDetailsDto>> GetProductById(
        int id, CancellationToken ct)
    {
        var result = await db.Products.AsNoTracking().Where(p => p.Id == id)
            .Select(p => new ProductDetailsDto(p.Id, p.CategoryId, p.Category.Name,
                p.Sku, p.Name, p.Description, p.Price, p.Stock, p.IsActive))
            .SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Товар {id} не знайдено.");
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType<ProductDetailsDto>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<ProductDetailsDto>> CreateProduct(
        SaveProductDto input, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([input.CategoryId], ct)
            ?? throw new NotFoundException($"Категорію {input.CategoryId} не знайдено.");
        if (await db.Products.AnyAsync(x => x.Sku == input.Sku, ct))
            throw new ConflictException($"Товар з артикулом {input.Sku} уже існує.");
        var row = new Product();
        row.CategoryId = input.CategoryId;
        row.Sku = input.Sku;
        row.Price = input.Price;
        row.Stock = input.Stock;
        row.IsActive = input.IsActive;
        row.Name = input.Name;
        row.Description = input.Description;
        db.Products.Add(row);
        await db.SaveChangesAsync(ct);
        var result = new ProductDetailsDto(row.Id, row.CategoryId, category.Name,
            row.Sku, row.Name, row.Description, row.Price, row.Stock, row.IsActive);
        return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> UpdateProduct(
        int id, SaveProductDto input, CancellationToken ct)
    {
        var row = await db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено товар з таким номером.");
        var category = await db.Categories.FindAsync([input.CategoryId], ct)
            ?? throw new NotFoundException($"Категорію {input.CategoryId} не знайдено.");
        if (await db.Products.AnyAsync(x => x.Sku == input.Sku && x.Id != id, ct))
            throw new ConflictException($"Товар з артикулом {input.Sku} уже існує.");
        row.CategoryId = input.CategoryId;
        row.Sku = input.Sku;
        row.Price = input.Price;
        row.Stock = input.Stock;
        row.IsActive = input.IsActive;
        row.Name = input.Name;
        row.Description = input.Description;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> DeleteProduct(
        int id, CancellationToken ct)
    {
        var row = await db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено товар з таким номером.");
        if (await db.OrderItems.AnyAsync(x => x.ProductId == id, ct))
            throw new ConflictException("Запис використовується.");
        db.Products.Remove(row);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
