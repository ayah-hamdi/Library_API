using Library.Application.DTOs.Auther;
using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AuthorResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var authors = await _authorService.GetAllAsync(cancellationToken);
        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _authorService.GetByIdAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorResponse>> Create([FromBody] CreateAuthorRequest request, CancellationToken cancellationToken)
    {
        var result = await _authorService.CreateAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _authorService.DeleteAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return NoContent();
    }

    private ActionResult MapError(ServiceError error, string? message)
    {
        return error switch
        {
            ServiceError.NotFound => NotFound(new { message }),
            ServiceError.Conflict => Conflict(new { message }),
            ServiceError.Validation => BadRequest(new { message }),
            _ => BadRequest(new { message })
        };
    }
}