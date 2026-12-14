using Microsoft.AspNetCore.Authorization;

namespace Shop.Api;

[ApiController, Route("api/users")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("/api/me")]
    [Authorize]
    [ProducesResponseType<MeDto>(200)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    public async Task<ActionResult<MeDto>> GetMe(
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetMeQuery(), ct);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType<PagedResult<UserListItemDto>>(200)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    public async Task<ActionResult<PagedResult<UserListItemDto>>> GetUsers(
        [FromQuery] PageQuery q, CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetUsersQuery(q), ct);
        return Ok(result);
    }

    [HttpPut("{id:int}/role")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ValidationProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(401)]
    [ProducesResponseType<ProblemDetails>(403)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> ChangeUserRole(
        int id, ChangeRoleDto input, CancellationToken ct)
    {
        await mediator.Send(
            new ChangeUserRoleCommand(id, input), ct);
        return NoContent();
    }
}
