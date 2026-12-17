
using App.DTOs.Authors; 
using App.DTOs.Books; 
using App.Interfaces.IBook;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{


    private readonly IBookService _bookservice;

    public BookController(IBookService bs)
    {
        _bookservice = bs;
    }

    [AllowAnonymous]
    [HttpGet(Name = "GetAllBooks")]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll(int PageNum, int PageSize)
    {
        IEnumerable<BookDto> books = await _bookservice.GetAllBooks(PageNum, PageSize);
        if (books == null || books.Count() == 0)
        {
            return NotFound();
        }
        else
        {
            return Ok(books);
        }

    }

    [Authorize(Roles = "Admin,Librarian")]
    [HttpPost(Name = "CreateNewBook")]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {  
            var book = await _bookservice.AddBook(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = book.Id },
                book);
    }


    [HttpGet("{Id:int}", Name = "GetBookById")]
    public async Task<IActionResult> GetById(int Id)
    {
        if (Id <= 0) { return BadRequest(); }
        var book = await _bookservice.GetBookById(Id);

        if (book == null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    [Authorize(Roles = "Admin,Librarian")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateBookDto dto)
    {
        try
        {
            var book = await _bookservice.UpdateBook(id, dto);

            if (book == null)
                return NotFound();

            return Ok(book);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _bookservice.DeleteBook(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
    
    
    
    [HttpGet("Search")]
public async Task<IActionResult> Search(
    [FromQuery] SearchBookDto filter)
{
    var books = await _bookservice.SearchAsync(filter);

    return Ok(books);
}
}