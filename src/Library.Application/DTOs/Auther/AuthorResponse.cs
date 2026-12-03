namespace Library.Application.DTOs.Auther;

public record AuthorResponse
{
    public int Id { get; init; }
    public string Name { get; init; }=String.Empty;
}