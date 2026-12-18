using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _db;

    public BooksController(LibraryContext db) => _db = db;

    private static BookDto ToDto(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Year = b.Year,
        Author = AuthorsController.ToDto(b.Author)
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? authorId)
    {
        var query = _db.Books.AsNoTracking().Include(b => b.Author).AsQueryable();

        if (authorId.HasValue)
            query = query.Where(b => b.AuthorId == authorId.Value);

        var books = await query.OrderBy(b => b.Id).ToListAsync();
        return Ok(books.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetOne(int id)
    {
        var book = await _db.Books.AsNoTracking().Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? NotFound() : Ok(ToDto(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookInputDto input)
    {
        var author = await _db.Authors.FindAsync(input.AuthorId);
        if (author is null) return AuthorNotFound();

        var book = new Book
        {
            Title = input.Title!.Trim(),
            Year = input.Year,
            Author = author
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = book.Id }, ToDto(book));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookInputDto input)
    {
        var book = await _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return NotFound();

        var author = await _db.Authors.FindAsync(input.AuthorId);
        if (author is null) return AuthorNotFound();

        book.Title = input.Title!.Trim();
        book.Year = input.Year;
        book.Author = author;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private ActionResult AuthorNotFound()
    {
        ModelState.AddModelError("authorId", "Autor o podanym id nie istnieje.");
        return ValidationProblem(ModelState);
    }
}
