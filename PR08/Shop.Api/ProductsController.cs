using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/products")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<ProductListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetProducts(
        [FromQuery] ProductQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetProductsQuery(q), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<ProductDetailsDto>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<ProductDetailsDto>> GetProductById(
        int id, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetProductByIdQuery(id), ct);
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
        var result = await mediator.Send(
            new CreateProductCommand(input), ct);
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
        await mediator.Send(
            new UpdateProductCommand(id, input), ct);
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
        await mediator.Send(
            new DeleteProductCommand(id), ct);
        return NoContent();
    }
}
