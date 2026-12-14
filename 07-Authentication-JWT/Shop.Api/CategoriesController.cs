using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/categories")]
public class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<CategoryDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetCategories(
        [FromQuery] PageQuery q, CancellationToken ct)
    {
        var rows = db.Categories.AsNoTracking();
        var sorted = q.Desc ? rows.OrderByDescending(c => c.Name)
            : rows.OrderBy(c => c.Name);
        var result = await sorted.Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToPagedResultAsync(q, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<CategoryDto>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<CategoryDto>> GetCategoryById(
        int id, CancellationToken ct)
    {
        var result = await db.Categories.AsNoTracking().Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Категорію {id} не знайдено.");
        return Ok(result);
    }

    [HttpGet("{id:int}/products")]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<ProductListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetCategoryProducts(
        int id, [FromQuery] PageQuery q, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == id, ct))
            throw new NotFoundException($"Категорію {id} не знайдено.");
        var rows = db.Products.AsNoTracking().Where(p => p.CategoryId == id);
        var sorted = q.Desc ? rows.OrderByDescending(p => p.Price)
            : rows.OrderBy(p => p.Price);
        var result = await sorted.ThenBy(p => p.Id)
            .Select(p => new ProductListItemDto(p.Id, p.Category.Name, p.Sku,
                p.Name, p.Price, p.Stock)).ToPagedResultAsync(q, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType<CategoryDto>(201)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<CategoryDto>> CreateCategory(
        SaveCategoryDto input, CancellationToken ct)
    {
        if (await db.Categories.AnyAsync(x => x.Name == input.Name, ct))
            throw new ConflictException($"Категорія {input.Name} уже існує.");
        var row = new Category();
        row.Name = input.Name;
        row.Description = input.Description;
        db.Categories.Add(row);
        await db.SaveChangesAsync(ct);
        var result = new CategoryDto(row.Id, row.Name, row.Description);
        return CreatedAtAction(nameof(GetCategoryById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> UpdateCategory(
        int id, SaveCategoryDto input, CancellationToken ct)
    {
        var row = await db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено категорію з таким номером.");
        if (await db.Categories.AnyAsync(x => x.Name == input.Name && x.Id != id, ct))
            throw new ConflictException($"Категорія {input.Name} уже існує.");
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
    public async Task<IActionResult> DeleteCategory(
        int id, CancellationToken ct)
    {
        var row = await db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено категорію з таким номером.");
        if (await db.Products.AnyAsync(x => x.CategoryId == id, ct))
            throw new ConflictException("Запис використовується.");
        db.Categories.Remove(row);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
