using Library.Application.Interfaces.Repository;
using Library.Domain.Entities;
using Library.Infrastructure.Presistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryDbContext _context;

    public AuthorRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Authores
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Author?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authores
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Authores
            .AsNoTracking()
            .AnyAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Author> AddAsync(Author author, CancellationToken cancellationToken)
    {
        await _context.Authores.AddAsync(author, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return author;
    }
    public async Task DeleteAsync(Author author, CancellationToken cancellationToken)
    {
        _context.Authores.Remove(author);
        await _context.SaveChangesAsync(cancellationToken);
    }
    
}