using Microsoft.AspNetCore.Mvc;
using LibraryWebAPI.Models.Entities;
using LibraryWebAPI.Repositories.Abstracts;

namespace LibraryWebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MemberController : ControllerBase
{
    private readonly IMemberRepo _memberRepo;

    public MemberController(IMemberRepo memberRepo)
    {
        _memberRepo = memberRepo;
    }

    [HttpGet("GetAllMember")]
    public IActionResult GetAllMember()
    {
        var result = _memberRepo.GetAll();

        if (result.Count == 0) return NotFound("Hec bir uzv tapilmadi");

        return Ok(result);
    }

    [HttpGet("GetMemberById/{id}")]
    public IActionResult GetMemberById(int id)
    {
        var result = _memberRepo.GetById(id);

        return result is null ? BadRequest("Uzv tapilmadi") : Ok(result);
    }

    [HttpPost("AddMember")]
    public IActionResult AddMember([FromBody] Member member)
    {
        _memberRepo.Add(member);
        return Ok("Uzv elave edildi");
    }
}
