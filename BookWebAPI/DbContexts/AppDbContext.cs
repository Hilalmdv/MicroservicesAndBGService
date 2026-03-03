using BookWebAPI.Models.Entities;

namespace BookWebAPI.DbContexts;

public class AppDbContext
{
    public List<Book> Books = new List<Book>()
    {
        new Book() { Title = "Harry Potter", Author = "J.K. Rowling" },
        new Book() { Title = "1984", Author = "George Orwell" },
        new Book() { Title = "Dune", Author = "Frank Herbert" },
    };
}
