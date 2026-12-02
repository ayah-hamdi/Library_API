using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Library.Infrastructure.Presistence;

public class LibraryDbContext :DbContext
{
 public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
 {  }
  public DbSet<Author> Authores=> Set<Author>();
  public DbSet<Book> Books=> Set<Book>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
   modelBuilder.Entity<Author>(entity =>
   {
entity.Property(a => a.Name).HasMaxLength(100).IsRequired();

   });
   modelBuilder.Entity<Book>(entity =>
    {

     entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
     entity.HasIndex(b => b.Isbn).IsUnique();
     entity.Property(b => b.Isbn).IsRequired().HasMaxLength(13);
     entity.HasOne(b=>b.Author).WithMany(a =>a.Books).HasForeignKey(b=>b.AuthorId);

    }
   );


  }
}