using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _db;

    public AuthorsController(LibraryContext db) => _db = db;

    internal static AuthorDto ToDto(Author a) => new()
    {
        Id = a.Id,
        FirstName = a.FirstName,
        LastName = a.LastName
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
    {
        var authors = await _db.Authors.AsNoTracking().OrderBy(a => a.Id).ToListAsync();
        return Ok(authors.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetOne(int id)
    {
        var author = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return author is null ? NotFound() : Ok(ToDto(author));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create(AuthorInputDto input)
    {
        var author = new Author
        {
            FirstName = input.FirstName!.Trim(),
            LastName = input.LastName!.Trim()
        };

        if (input.Books is not null)
        {
            foreach (var b in input.Books)
                author.Books.Add(new Book { Title = b.Title!.Trim(), Year = b.Year });
        }

        _db.Authors.Add(author);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = author.Id }, ToDto(author));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorInputDto input)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author is null) return NotFound();

        author.FirstName = input.FirstName!.Trim();
        author.LastName = input.LastName!.Trim();
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author is null) return NotFound();

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
