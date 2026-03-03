namespace LibraryWebAPI.Models.Entities;

public class Member
{
    private static int _staticId = 1;
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }

    public Member()
    {
        Id = _staticId++;
    }
}
