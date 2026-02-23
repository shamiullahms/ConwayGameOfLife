using Microsoft.AspNetCore.Mvc;
using ConwayGameOfLife.API.Models;
using ConwayGameOfLife.API.Services;

namespace ConwayGameOfLife.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameOfLifeController : ControllerBase
{
    private readonly IGameService _service;

    public GameOfLifeController(IGameService service)
    {
        _service = service;
    }

    /// <summary>
    /// Uploads a new Game of Life board state and returns its ID.
    /// State is a 2D array where 1=live cell, 0=dead cell.
    /// </summary>
    /// <returns>201 Created with Location header</returns>
    [HttpPost]
    [ProducesResponseType(typeof(UploadBoardResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UploadBoardResponse>> UploadBoard([FromBody] UploadBoardRequest request)
    {
        try
        {
            var result = await _service.UploadBoardAsync(request);

            return CreatedAtAction(nameof(GetBoard), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    // Get current state
    // GET: api/GameOfLife/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BoardStateResponse>> GetBoard(Guid id)
    {
        try
        {
            var result = await _service.GetCurrentStateAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse(ex.Message));
        }
    }

    // 2. Get next state
    // PUT: api/GameOfLife/{id}/next
    [HttpPut("{id:guid}/next")]
    public async Task<ActionResult<BoardStateResponse>> GetNextState(Guid id)
    {
        try
        {
            var result = await _service.GetNextStateAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse(ex.Message));
        }
    }

    // 3. Get X number of states away
    // PUT: api/GameOfLife/{id}/advance/{steps}
    [HttpPut("{id:guid}/advance/{steps:int}")]
    public async Task<ActionResult<BoardStateResponse>> AdvanceSteps(Guid id, int steps)
    {
        try
        {
            var result = await _service.AdvanceStepsAsync(id, steps);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    // 4. Get final state or error
    // PUT: api/GameOfLife/{id}/final?maxAttempts=1000
    [HttpPut("{id:guid}/final")]
    public async Task<ActionResult<FinalStateResponse>> GetFinalState(Guid id, [FromQuery] int maxAttempts)
    {
        try
        {
            var result = await _service.GetFinalStateAsync(id, maxAttempts);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ErrorResponse(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            // Did not converge after maxAttempts
            return UnprocessableEntity(new ErrorResponse(ex.Message));
        }
    }
}
