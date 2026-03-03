using BookWebAPI.DbContexts;
using BookWebAPI.Models.Entities;
using BookWebAPI.Repositories.Abstracts;

namespace BookWebAPI.Repositories.Concretes;

public class BookRepo : IBookRepo
{
    private readonly AppDbContext _appDbContext;

    public BookRepo(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public void Add(Book book)
    {
        _appDbContext.Books.Add(book);
    }

    public List<Book> GetAll()
    {
        return _appDbContext.Books;
    }

    public Book GetById(int id)
    {
        return _appDbContext.Books.FirstOrDefault(x => x.Id == id)!;
    }
}
