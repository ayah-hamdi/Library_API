using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repository;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync(CancellationToken cancellationToken);
    Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool>ExistsAsync(int id, CancellationToken cancellationToken);
    Task<Author> AddAsync(Author author, CancellationToken cancellationToken);

    Task DeleteAsync(Author author, CancellationToken cancellationToken);
}