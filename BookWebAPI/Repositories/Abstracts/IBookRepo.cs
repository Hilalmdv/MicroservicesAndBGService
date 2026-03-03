using BookWebAPI.Models.Entities;

namespace BookWebAPI.Repositories.Abstracts;

public interface IBookRepo
{
    List<Book> GetAll();
    Book GetById(int id);
    void Add(Book book);
}
