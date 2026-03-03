using LibraryWebAPI.Models.Entities;

namespace LibraryWebAPI.DbContexts;

public class AppDbContext
{
    public List<Member> Members = new List<Member>()
    {
        new Member() { FullName = "Aydin Selimov", Email = "aydin@mail.com" },
        new Member() { FullName = "Gunel Aliyeva", Email = "gunel@mail.com" },
        new Member() { FullName = "Tural Mammadov", Email = "tural@mail.com" },
    };
}
