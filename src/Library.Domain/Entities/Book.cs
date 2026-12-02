namespace Library.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublishedYear { set; get; } 
    public int AuthorId { get; set; } 
    public Authors Author { get; set; } = null!;
}