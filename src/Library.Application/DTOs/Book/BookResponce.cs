namespace Library.Application.DTOs.Book;

public record BookResponce
{
    public int Id { get; init; }
    public string Title { get; init; } =string.Empty;
    public string Isbn { get; init; }=string.Empty;
    public int PublishedYear { get; init; }
    public int AuthorId { get; init; } 
    public string AuthorName { get; init; }=string.Empty;
}