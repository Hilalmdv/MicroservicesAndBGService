using LibraryWebAPI.DbContexts;
using LibraryWebAPI.Models.Entities;
using LibraryWebAPI.Repositories.Abstracts;

namespace LibraryWebAPI.Repositories.Concretes;

public class MemberRepo : IMemberRepo
{
    private readonly AppDbContext _appDbContext;

    public MemberRepo(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public void Add(Member member)
    {
        _appDbContext.Members.Add(member);
    }

    public List<Member> GetAll()
    {
        return _appDbContext.Members;
    }

    public Member GetById(int id)
    {
        return _appDbContext.Members.FirstOrDefault(x => x.Id == id)!;
    }
}
