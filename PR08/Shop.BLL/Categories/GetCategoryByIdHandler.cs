namespace Shop.BLL;

public record GetCategoryByIdQuery(int Id)
    : IRequest<CategoryDto>;

public class GetCategoryByIdHandler(AppDbContext db)
    : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<CategoryDto> Handle(
        GetCategoryByIdQuery request, CancellationToken ct)
    {
        var id = request.Id;
        return await db.Categories.AsNoTracking().Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Категорію {id} не знайдено.");
    }
}
