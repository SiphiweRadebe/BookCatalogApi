// ===== 1. Enhanced Controller with Detailed Error Logging =====
using BookCatalog.Application.DTOs;
using BookCatalog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> Get()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                return StatusCode(500, "An error occurred while retrieving books");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> Get(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                if (book == null)
                    return NotFound($"Book with ID {id} not found");

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID {BookId}", id);
                return StatusCode(500, "An error occurred while retrieving the book");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto dto)
        {
            var updated = await _bookService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);
            if (deleted == null)
                return NotFound();

            return NoContent(); // 204 - deleted successfully, no response body needed
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> Post([FromBody] CreateBookDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("POST request received with null DTO");
                return BadRequest("Request body cannot be null");
            }

            // Log the incoming data
            _logger.LogInformation("Creating book: Title='{Title}', Author='{Author}', Year={Year}, Genre='{Genre}'",
                dto.Title, dto.Author, dto.YearPublished, dto.Genre);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid ModelState: {Errors}",
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }

            try
            {
                var createdBook = await _bookService.CreateAsync(dto);
                _logger.LogInformation("Successfully created book with ID {BookId}", createdBook.Id);
                return CreatedAtAction(nameof(Get), new { id = createdBook.Id }, createdBook);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error creating book: {Message}. Inner: {InnerMessage}",
                    dbEx.Message, dbEx.InnerException?.Message ?? "No inner exception");

                return StatusCode(500, new
                {
                    error = "Database error occurred while creating the book",
                    details = dbEx.InnerException?.Message ?? dbEx.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating book: {Message}", ex.Message);
                return StatusCode(500, new
                {
                    error = "An error occurred while creating the book",
                    details = ex.Message
                });
            }
        }
    }
}