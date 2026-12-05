using FluentValidation;
using Library.Application.DTOs.Book;
using Library.Application.Interfaces.Repository;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;
using Library.Infrastructure.Services;
using NSubstitute;
using Xunit;

namespace Library.Application.Tests;

public class BookServiceTests
{
    private readonly IBookRepository _bookRepository = Substitute.For<IBookRepository>();
    private readonly IAuthorRepository _authorRepository = Substitute.For<IAuthorRepository>();
    private readonly BookService _sut;

    public BookServiceTests()
    {
        // عدّلي الـ namespace إذا كان BookService في Library.Infrastructure.Services أو Library.Application.Services
        _sut = new BookService(_bookRepository, _authorRepository,Substitute.For<IValidator<CreateBookRequest>>());
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsSuccessAndCallsAddOnce()
    {
        // Arrange
        var request = new CreateBookRequest
        {
            Title = "Clean Code",
            Isbn = "9780132350884",
            PublishedYear = 2008,
            AuthorId = 1
        };

        _authorRepository.ExistsAsync(1, Arg.Any<CancellationToken>())
            .Returns(true);

        _bookRepository.IsbnExistsAsync(request.Isbn, null, Arg.Any<CancellationToken>())
            .Returns(false);

        _bookRepository.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => new Book
            {
                Id = 1,
                Title = request.Title,
                Isbn = request.Isbn,
                PublishedYear = request.PublishedYear,
                AuthorId = request.AuthorId,
                Author = new Author { Id = 1, Name = "Robert C. Martin" }
            });

        // Act
        var result = await _sut.CreateAsync(request, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Clean Code", result.Value!.Title);
        await _bookRepository.Received(1).AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenIsbnAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var request = new CreateBookRequest
        {
            Title = "Clean Code",
            Isbn = "9780132350884",
            PublishedYear = 2008,
            AuthorId = 1
        };

        _authorRepository.ExistsAsync(1, Arg.Any<CancellationToken>())
            .Returns(true);

        _bookRepository.IsbnExistsAsync(request.Isbn, null, Arg.Any<CancellationToken>())
            .Returns(true);

        // Act
        var result = await _sut.CreateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceError.Conflict, result.Error);
        await _bookRepository.DidNotReceive().AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenAuthorDoesNotExist_ReturnsValidation()
    {
        // Arrange
        var request = new CreateBookRequest
        {
            Title = "Clean Code",
            Isbn = "9780132350884",
            PublishedYear = 2008,
            AuthorId = 999
        };

        _authorRepository.ExistsAsync(999, Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _sut.CreateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceError.Validation, result.Error);
        await _bookRepository.DidNotReceive().AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenPublishedYearIsInFuture_ReturnsValidation()
    {
        // Arrange
        var request = new CreateBookRequest
        {
            Title = "Future Book",
            Isbn = "9780132350884",
            PublishedYear = DateTime.UtcNow.Year + 5,
            AuthorId = 1
        };

        // Act
        var result = await _sut.CreateAsync(request, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceError.Validation, result.Error);
        await _bookRepository.DidNotReceive().AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenBookNotFound_ReturnsNotFound()
    {
        // Arrange
        _bookRepository.GetByIdAsync(10, Arg.Any<CancellationToken>())
            .Returns((Book?)null);

        // Act
        var result = await _sut.GetByIdAsync(10, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceError.NotFound, result.Error);
    }

    [Fact]
    public async Task UpdateAsync_WhenKeepingSameIsbn_ReturnsSuccess()
    {
        // Arrange
        var bookId = 1;
        var existingBook = new Book
        {
            Id = bookId,
            Title = "Old Title",
            Isbn = "9780132350884",
            PublishedYear = 2008,
            AuthorId = 1
        };

        var request = new UpdateBookRequest
        {
            Title = "Updated Title",
            Isbn = "9780132350884",
            PublishedYear = 2008,
            AuthorId = 1
        };

        _bookRepository.GetByIdAsync(bookId, Arg.Any<CancellationToken>())
            .Returns(existingBook);

        _authorRepository.ExistsAsync(1, Arg.Any<CancellationToken>())
            .Returns(true);

        _bookRepository.IsbnExistsAsync(request.Isbn, bookId, Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _sut.UpdateAsync(bookId, request, CancellationToken.None);

        // Assert
        Assert.True((bool)result.IsSuccess);
        Assert.True((bool)result.Value);
        await _bookRepository.Received(1).UpdateAsync(existingBook, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenBookNotFound_ReturnsNotFound()
    {
        // Arrange
        _bookRepository.GetByIdAsync(50, Arg.Any<CancellationToken>())
            .Returns((Book?)null);

        // Act
        var result = await _sut.DeleteAsync(50, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ServiceError.NotFound, result.Error);
        await _bookRepository.DidNotReceive().DeleteAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
    }
}