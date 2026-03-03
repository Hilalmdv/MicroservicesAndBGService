namespace BookWebAPI.Models.Entities;

public class Book
{
    private static int _staticId = 1;
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }

    public Book()
    {
        Id = _staticId++;
    }
}
