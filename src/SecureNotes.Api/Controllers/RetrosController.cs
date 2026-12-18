using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureNotes.Api.Extensions;
using SecureNotes.Application.Retros;

namespace SecureNotes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class RetrosController : ControllerBase
{
    private readonly IRetroService _retros;

    public RetrosController(IRetroService retros)
    {
        _retros = retros;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RetroBoardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RetroBoardDto>>> GetMine(CancellationToken cancellationToken)
    {
        var boards = await _retros.GetMineAsync(User.GetUserId(), cancellationToken);
        return Ok(boards);
    }

    [HttpPost]
    [ProducesResponseType(typeof(RetroBoardDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RetroBoardDto>> Create(
        [FromBody] CreateRetroBoardRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var board = await _retros.CreateAsync(User.GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetByCode), new { code = board.JoinCode }, board);
    }

    [HttpGet("code/{code}")]
    [ProducesResponseType(typeof(RetroBoardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RetroBoardDto>> GetByCode(string code, CancellationToken cancellationToken)
    {
        var board = await _retros.GetByJoinCodeAsync(User.GetUserId(), code, cancellationToken);
        return Ok(board);
    }

    [HttpPost("code/{code}/lock")]
    [ProducesResponseType(typeof(RetroBoardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RetroBoardDto>> Lock(string code, CancellationToken cancellationToken)
    {
        var board = await _retros.LockAsync(User.GetUserId(), code, cancellationToken);
        return Ok(board);
    }
}