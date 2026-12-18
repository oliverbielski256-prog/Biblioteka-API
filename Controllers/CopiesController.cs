using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryContext _db;

    public CopiesController(LibraryContext db) => _db = db;

    private static CopyDto ToDto(BookCopy c) => new() { Id = c.Id, BookId = c.BookId };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDto>>> GetAll([FromQuery] int? bookId)
    {
        var query = _db.Copies.AsNoTracking().AsQueryable();

        if (bookId.HasValue)
            query = query.Where(c => c.BookId == bookId.Value);

        var copies = await query.OrderBy(c => c.Id).ToListAsync();
        return Ok(copies.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyDto>> GetOne(int id)
    {
        var copy = await _db.Copies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return copy is null ? NotFound() : Ok(ToDto(copy));
    }

    [HttpPost]
    public async Task<ActionResult<CopyDto>> Create(CopyInputDto input)
    {
        if (!await _db.Books.AnyAsync(b => b.Id == input.BookId)) return BookNotFound();

        var copy = new BookCopy { BookId = input.BookId!.Value };
        _db.Copies.Add(copy);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = copy.Id }, ToDto(copy));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CopyInputDto input)
    {
        var copy = await _db.Copies.FindAsync(id);
        if (copy is null) return NotFound();

        if (!await _db.Books.AnyAsync(b => b.Id == input.BookId)) return BookNotFound();

        copy.BookId = input.BookId!.Value;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await _db.Copies.FindAsync(id);
        if (copy is null) return NotFound();

        _db.Copies.Remove(copy);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private ActionResult BookNotFound()
    {
        ModelState.AddModelError("bookId", "Książka o podanym id nie istnieje.");
        return ValidationProblem(ModelState);
    }
}
