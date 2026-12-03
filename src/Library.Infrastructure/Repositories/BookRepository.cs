using Library.Domain.Entities;
using Library.Application.Interfaces;
using Library.Application.Interfaces.Repository;
using Library.Infrastructure.Presistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Book>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken)
    {
        return await _context.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .Where(b => b.AuthorId == authorId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId, CancellationToken cancellationToken)
    {
        var query = _context.Books
            .AsNoTracking()
            .Where(b => b.Isbn == isbn);

        if (excludeBookId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        await _context.Books.AddAsync(book, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Book book, CancellationToken cancellationToken)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Book book, CancellationToken cancellationToken)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync(cancellationToken);
    }
}