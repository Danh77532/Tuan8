using Asm8Api.Data;
using Asm8Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Asm8Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookAPIController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookAPIController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<Book>>> Search(string? keySearch)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keySearch))
            {
                query = query.Where(b => b.Title.Contains(keySearch));
            }

            var books = await query.ToListAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetById(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<Book>> Add([FromBody] Book book)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == book.CategoryId);
            if (!categoryExists)
                return BadRequest("CategoryId không tồn tại");

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var createdBook = await _context.Books
                .Include(b => b.Category)
                .FirstAsync(b => b.Id == book.Id);

            return Ok(createdBook);
        }

        [HttpPut("Edit/{id}")]
        public async Task<IActionResult> Edit(int id, [FromBody] Book book)
        {
            if (id != book.Id)
                return BadRequest("Id không khớp");

            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
                return NotFound();

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == book.CategoryId);
            if (!categoryExists)
                return BadRequest("CategoryId không tồn tại");

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Quantity = book.Quantity;
            existingBook.Image = book.Image;
            existingBook.Description = book.Description;
            existingBook.CategoryId = book.CategoryId;

            await _context.SaveChangesAsync();

            var updatedBook = await _context.Books
                .Include(b => b.Category)
                .FirstAsync(b => b.Id == id);

            return Ok(updatedBook);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return Ok("Xóa thành công");
        }
    }
}
