
using App.DTOs.Authors;
using App.DTOs.Books; 
using App.Interfaces.IAuthor;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{


    private readonly IAuthorService _authorservice;

    public AuthorController(IAuthorService authorService)
    {
        _authorservice = authorService;
    }


    [HttpGet(Name = "GetAllAuthors")]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll(int PageNum, int PageSize)
    {
        IEnumerable<AuthorDto> authors = await _authorservice.GetAllAuthor(PageNum, PageSize);
        if (authors == null || authors.Count() == 0)
        {
            return NotFound();
        }
        else
        {
            return Ok(authors);
        }

    }


    [HttpPost(Name = "CreateNewAuthor")]
    public async Task<IActionResult> Create(CreateAuthorDto dto)
    {
         var author = await _authorservice.AddAuthor(dto);
         
         return CreatedAtAction(
            nameof(GetById),
            new { id = author.Id },
            author);
    }


    [HttpGet("{Id:int}", Name = "GetAuthorById")]
    public async Task<IActionResult> GetById(int Id)
    {
        if (Id <= 0) { return BadRequest(); }
        var author = await _authorservice.GetAuthorById(Id);

        if (author == null)
        {
            return NotFound();
        }

        return Ok(author);
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateAuthorDto dto)
    {
        var author = await _authorservice.UpdateAuthor(id, dto);

        if (author == null)
            return NotFound();

        return Ok(author);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _authorservice.DeleteAuthor(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}