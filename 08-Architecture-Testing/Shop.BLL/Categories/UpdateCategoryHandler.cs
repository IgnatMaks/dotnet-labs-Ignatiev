namespace Shop.BLL;

public record UpdateCategoryCommand(int Id, SaveCategoryDto Input)
    : IRequest;

public class UpdateCategoryHandler(AppDbContext db)
    : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(
        UpdateCategoryCommand request, CancellationToken ct)
    {
        var id = request.Id;
        var input = request.Input;
        var row = await db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Не знайдено категорію з таким номером.");
        if (await db.Categories.AnyAsync(x => x.Name == input.Name && x.Id != id, ct))
            throw new ConflictException($"Категорія {input.Name} уже існує.");
        row.Name = input.Name;
        row.Description = input.Description;
        await db.SaveChangesAsync(ct);
    }
}
