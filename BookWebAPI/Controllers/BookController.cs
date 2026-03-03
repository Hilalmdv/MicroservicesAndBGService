using Microsoft.AspNetCore.Mvc;
using BookWebAPI.Models.Entities;
using BookWebAPI.Repositories.Abstracts;

namespace BookWebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookRepo _bookRepo;

    public BookController(IBookRepo bookRepo)
    {
        _bookRepo = bookRepo;
    }

    [HttpGet("GetAllBook")]
    public IActionResult GetAllBook()
    {
        var result = _bookRepo.GetAll();

        if (result.Count == 0) return NotFound("Kitabxanada kitab yoxdur");

        return Ok(result);
    }

    [HttpGet("GetBookById/{id}")]
    public IActionResult GetBookById(int id)
    {
        var result = _bookRepo.GetById(id);

        return result is null ? BadRequest("Kitab tapilmadi") : Ok(result);
    }

    [HttpPost("AddBook")]
    public IActionResult AddBook([FromBody] Book book)
    {
        _bookRepo.Add(book);
        return Ok("Kitab elave edildi");
    }
}
