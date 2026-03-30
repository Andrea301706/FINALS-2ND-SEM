namespace Library.Book.Infrastructure.Models; 
public class NewBooks
{ 
    public int Id { get; set; } 
    public string ISBN { get; set; } = ""; 
    public string Title { get; set; } = ""; 
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public int CopiesAvailable{ get; set; }
}
