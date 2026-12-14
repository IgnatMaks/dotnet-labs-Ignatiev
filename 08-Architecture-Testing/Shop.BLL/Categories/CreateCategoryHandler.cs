namespace Shop.BLL;

public record CreateCategoryCommand(SaveCategoryDto Input)
    : IRequest<CategoryDto>;

public class CreateCategoryHandler(AppDbContext db)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(
        CreateCategoryCommand request, CancellationToken ct)
    {
        var input = request.Input;
        if (await db.Categories.AnyAsync(x => x.Name == input.Name, ct))
            throw new ConflictException($"Категорія {input.Name} уже існує.");
        var row = new Category();
        row.Name = input.Name;
        row.Description = input.Description;
        db.Categories.Add(row);
        await db.SaveChangesAsync(ct);
        return new CategoryDto(row.Id, row.Name, row.Description);
    }
}
