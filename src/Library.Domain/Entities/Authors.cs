namespace Library.Domain.Entities;

public class Authors
{
    
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public List<Book> Books { get; set; } = [];

}