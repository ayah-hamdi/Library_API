using System.ComponentModel.DataAnnotations;
namespace Library.Application.DTOs.Book;

public class CreateBookRequest
{
    [Required, MaxLength(200)] 
    public string Title { get; init; } = string.Empty;
    [Required,RegularExpression(@"^\d{13}$",ErrorMessage = "The field ISBN must contain 13 digits!")]
    public string Isbn { get; init; }=string.Empty;
    public int PublishedYear { get; init; }
    [Range(1,int.MaxValue)]
    public int AuthorId { get; init; }
    
}