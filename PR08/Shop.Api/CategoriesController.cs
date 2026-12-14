using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/categories")]
public class CategoriesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<CategoryDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetCategories(
        [FromQuery] PageQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetCategoriesQuery(q), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<CategoryDto>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<CategoryDto>> GetCategoryById(
        int id, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetCategoryByIdQuery(id), ct);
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
        var result = await mediator.Send(
            new GetCategoryProductsQuery(id, q), ct);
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
        var result = await mediator.Send(
            new CreateCategoryCommand(input), ct);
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
        await mediator.Send(
            new UpdateCategoryCommand(id, input), ct);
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
        await mediator.Send(
            new DeleteCategoryCommand(id), ct);
        return NoContent();
    }
}
