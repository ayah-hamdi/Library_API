using FluentValidation;
using Library.Application.DTOs.Book;
using Library.Application.Interfaces.Repository;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;

namespace Library.Infrastructure.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IValidator<CreateBookRequest> _createBookValidator;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        IValidator<CreateBookRequest> createBookValidator)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _createBookValidator = createBookValidator;
    }

    public async Task<List<BookResponce>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);

        return books.Select(MapToResponse).ToList();
    }

    public async Task<ServiceResult<BookResponce>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);

        if (book is null)
        {
            return ServiceResult<BookResponce>.Fail(ServiceError.NotFound, "Book not found.");
        }

        return ServiceResult<BookResponce>.Success(MapToResponse(book));
    }

    public async Task<ServiceResult<BookResponce>> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _createBookValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            return ServiceResult<BookResponce>.Fail(ServiceError.Validation, errors);
        }

        if (request.PublishedYear > DateTime.UtcNow.Year)
        {
            return ServiceResult<BookResponce>.Fail(ServiceError.Validation, "Published year cannot be in the future.");
        }

        var authorExists = await _authorRepository.ExistsAsync(request.AuthorId, cancellationToken);
        if (!authorExists)
        {
            return ServiceResult<BookResponce>.Fail(ServiceError.Validation, "Author does not exist.");
        }

        var isbnExists = await _bookRepository.IsbnExistsAsync(request.Isbn, null, cancellationToken);
        if (isbnExists)
        {
            return ServiceResult<BookResponce>.Fail(ServiceError.Conflict, "A book with this ISBN already exists.");
        }

        var book = new Book
        {
            Title = request.Title.Trim(),
            Isbn = request.Isbn.Trim(),
            PublishedYear = request.PublishedYear,
            AuthorId = request.AuthorId
        };

        await _bookRepository.AddAsync(book, cancellationToken);

        var createdBook = await _bookRepository.GetByIdAsync(book.Id, cancellationToken) ?? book;

        return ServiceResult<BookResponce>.Success(MapToResponse(createdBook));
    }

    public async Task<ServiceResult<bool>> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (existingBook is null)
        {
            return ServiceResult<bool>.Fail(ServiceError.NotFound, "Book not found.");
        }

        var authorExists = await _authorRepository.ExistsAsync(request.AuthorId, cancellationToken);
        if (!authorExists)
        {
            return ServiceResult<bool>.Fail(ServiceError.NotFound, "Author not found.");
        }

        var isbnExists = await _bookRepository.IsbnExistsAsync(request.Isbn, id, cancellationToken);
        if (isbnExists)
        {
            return ServiceResult<bool>.Fail(ServiceError.Conflict, "Another book already uses this ISBN.");
        }

        existingBook.Title = request.Title.Trim();
        existingBook.Isbn = request.Isbn.Trim();
        existingBook.PublishedYear = request.PublishedYear;
        existingBook.AuthorId = request.AuthorId;

        await _bookRepository.UpdateAsync(existingBook, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return ServiceResult<bool>.Fail(ServiceError.NotFound, "Book not found.");
        }

        await _bookRepository.DeleteAsync(book, cancellationToken);

        return ServiceResult<bool>.Success(true);
    }

    private static BookResponce MapToResponse(Book book)
    {
        return new BookResponce
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublishedYear = book.PublishedYear,
            AuthorId = book.AuthorId,
            AuthorName = book.Author?.Name ?? string.Empty
        };
    }
}