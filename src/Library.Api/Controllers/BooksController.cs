using Library.Application.DTOs.Book;
using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookResponce>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _bookService.GetAllAsync(cancellationToken);
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponce>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _bookService.GetByIdAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<BookResponce>> Create([FromBody] CreateBookRequest request, CancellationToken cancellationToken)
    {
        var result = await _bookService.CreateAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookRequest request, CancellationToken cancellationToken)
    {
        var result = await _bookService.UpdateAsync(id, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return MapError(result.Error, result.Message);
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _bookService.DeleteAsync(id, cancellationToken);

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