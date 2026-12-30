namespace RestWithASPNET10Erudio.Data.DTO;

public class BookDTO
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    DateTime LaunchDate { get; set; }
}
