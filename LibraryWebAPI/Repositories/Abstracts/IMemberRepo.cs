using LibraryWebAPI.Models.Entities;

namespace LibraryWebAPI.Repositories.Abstracts;

public interface IMemberRepo
{
    List<Member> GetAll();
    Member GetById(int id);
    void Add(Member member);
}
