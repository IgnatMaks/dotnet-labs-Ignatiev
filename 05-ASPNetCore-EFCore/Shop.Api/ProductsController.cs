namespace Shop.Api;

[ApiController, Route("api/products")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(CancellationToken ct)
    {
        var rows = await db.Products.AsNoTracking().OrderBy(p => p.Name)
            .ToListAsync(ct);
        return Ok(rows.Select(p => p.ToDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
    {
        var row = await db.Products.FindAsync([id], ct);
        return row is null ? NotFound() : Ok(row.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(SaveProductDto input,
        CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId, ct))
            return NotFound();
        if (await db.Products.AnyAsync(p => p.Sku == input.Sku, ct))
            return Conflict($"Товар з артикулом {input.Sku} уже існує.");
        var row = new Product();
        row.Apply(input);
        db.Products.Add(row);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = row.Id }, row.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveProductDto input,
        CancellationToken ct)
    {
        var row = await db.Products.FindAsync([id], ct);
        if (row is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId, ct))
            return NotFound();
        if (await db.Products.AnyAsync(p => p.Sku == input.Sku && p.Id != id, ct))
            return Conflict($"Товар з артикулом {input.Sku} уже існує.");
        row.Apply(input);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var row = await db.Products.FindAsync([id], ct);
        if (row is null) return NotFound();
        if (await db.OrderItems.AnyAsync(i => i.ProductId == id, ct))
            return Conflict("Товар є в замовленнях.");
        db.Products.Remove(row);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
