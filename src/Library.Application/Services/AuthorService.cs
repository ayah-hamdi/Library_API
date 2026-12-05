using Library.Application.DTOs.Auther;
using Library.Application.Interfaces.Repository;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<List<AuthorResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var authors = await _authorRepository.GetAllAsync(cancellationToken);

        return authors.Select(a => new AuthorResponse
        {
            Id = a.Id,
            Name = a.Name
        }).ToList();
    }

    public async Task<ServiceResult<AuthorResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(id, cancellationToken);

        if (author is null)
        {
            return ServiceResult<AuthorResponse>.Fail(ServiceError.NotFound, "Author not found.");
        }

        return ServiceResult<AuthorResponse>.Success(new AuthorResponse
        {
            Id = author.Id,
            Name = author.Name
        });
    }

    public async Task<ServiceResult<AuthorResponse>> CreateAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return ServiceResult<AuthorResponse>.Fail(ServiceError.Validation, "Author name is required.");
        }

        var author = new Author
        {
            Name = request.Name.Trim()
        };

        var created = await _authorRepository.AddAsync(author, cancellationToken);

        return ServiceResult<AuthorResponse>.Success(new AuthorResponse
        {
            Id = created.Id,
            Name = created.Name
        });
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(id, cancellationToken);

        if (author is null)
        {
            return ServiceResult<bool>.Fail(ServiceError.NotFound, "Author not found.");
        }

        await _authorRepository.DeleteAsync(author, cancellationToken);
        return ServiceResult<bool>.Success(true);
    }
    
}