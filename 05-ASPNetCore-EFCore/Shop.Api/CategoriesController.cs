namespace Shop.Api;

[ApiController, Route("api/categories")]
public class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken ct)
    {
        var rows = await db.Categories.AsNoTracking().OrderBy(c => c.Name)
            .ToListAsync(ct);
        return Ok(rows.Select(c => c.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var row = await db.Categories.FindAsync([id], ct);
        return row is null ? NotFound() : Ok(row.ToDto());
    }

    [HttpGet("{id:int}/products")]
    public async Task<ActionResult<List<ProductDto>>> Products(int id, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == id, ct))
            return NotFound();
        var rows = await db.Products.AsNoTracking().Where(p => p.CategoryId == id)
            .OrderBy(p => p.Price).ToListAsync(ct);
        return Ok(rows.Select(p => p.ToDto()));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(SaveCategoryDto input,
        CancellationToken ct)
    {
        if (await db.Categories.AnyAsync(c => c.Name == input.Name, ct))
            return Conflict("Категорія з такою назвою вже існує.");
        var row = new Category { Name = input.Name, Description = input.Description };
        db.Categories.Add(row);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = row.Id }, row.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveCategoryDto input,
        CancellationToken ct)
    {
        var row = await db.Categories.FindAsync([id], ct);
        if (row is null) return NotFound();
        if (await db.Categories.AnyAsync(c => c.Name == input.Name && c.Id != id, ct))
            return Conflict("Назва зайнята.");
        row.Name = input.Name;
        row.Description = input.Description;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var row = await db.Categories.FindAsync([id], ct);
        if (row is null) return NotFound();
        if (await db.Products.AnyAsync(p => p.CategoryId == id, ct))
            return Conflict("Категорія містить товари.");
        db.Categories.Remove(row);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
