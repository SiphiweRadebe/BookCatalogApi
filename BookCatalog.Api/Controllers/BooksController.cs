using BookCatalog.Application.Common;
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
        private IBookService @object;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<BookDto>>>> Get()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(ApiResponse<IEnumerable<BookDto>>.SuccessResponse(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                return StatusCode(500, ApiResponse<IEnumerable<BookDto>>.FailureResponse("An error occurred while retrieving books"));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<BookDto>>> Get(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                if (book == null)
                {
                    return NotFound(ApiResponse<BookDto>.FailureResponse($"Book with ID {id} not found"));
                }

                return Ok(ApiResponse<BookDto>.SuccessResponse(book));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID {BookId}", id);
                return StatusCode(500, ApiResponse<BookDto>.FailureResponse("An error occurred while retrieving the book"));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookDto>>> Post([FromBody] CreateBookDto dto)
        {
            if (dto == null)
            {
                _logger.LogWarning("POST request received with null DTO");
                return BadRequest(ApiResponse<BookDto>.FailureResponse("Request body cannot be null"));
            }

            _logger.LogInformation(
                "Creating book: Title='{Title}', Author='{Author}', Year={Year}, Genre='{Genre}'",
                dto.Title, dto.Author, dto.YearPublished, dto.Genre);

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                _logger.LogWarning("Invalid ModelState: {Errors}", errors);
                return BadRequest(ApiResponse<BookDto>.FailureResponse($"Validation errors: {errors}"));
            }

            try
            {
                var createdBook = await _bookService.CreateAsync(dto);
                _logger.LogInformation("Successfully created book with ID {BookId}", createdBook.Id);

                return CreatedAtAction(nameof(Get), new { id = createdBook.Id },
                    ApiResponse<BookDto>.SuccessResponse(createdBook, "Book created successfully"));
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error creating book: {Message}. Inner: {InnerMessage}",
                    dbEx.Message, dbEx.InnerException?.Message ?? "No inner exception");

                return StatusCode(500,
                    ApiResponse<BookDto>.FailureResponse("Database error occurred while creating the book"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating book: {Message}", ex.Message);
                return StatusCode(500,
                    ApiResponse<BookDto>.FailureResponse("An error occurred while creating the book"));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<BookDto>>> UpdateBook(int id, [FromBody] UpdateBookDto dto)
        {
            if (dto == null)
            {
                return BadRequest(ApiResponse<BookDto>.FailureResponse("Request body cannot be null"));
            }

            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(ApiResponse<BookDto>.FailureResponse($"Validation errors: {errors}"));
            }

            try
            {
                var updated = await _bookService.UpdateAsync(id, dto);
                if (updated == null)
                {
                    return NotFound(ApiResponse<BookDto>.FailureResponse($"Book with ID {id} not found"));
                }

                return Ok(ApiResponse<BookDto>.SuccessResponse(updated, "Book updated successfully"));
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error updating book: {Message}", dbEx.Message);
                return StatusCode(500, ApiResponse<BookDto>.FailureResponse("Database error occurred while updating the book"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating book: {Message}", ex.Message);
                return StatusCode(500, ApiResponse<BookDto>.FailureResponse("An error occurred while updating the book"));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<string>>> DeleteBook(int id)
        {
            try
            {
                var deleted = await _bookService.DeleteAsync(id);
                if (deleted == null)
                {
                    return NotFound(ApiResponse<string>.FailureResponse($"Book with ID {id} not found"));
                }

                return Ok(ApiResponse<string>.SuccessResponse(null, "Book deleted successfully"));
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error deleting book: {Message}", dbEx.Message);
                return StatusCode(500, ApiResponse<string>.FailureResponse("Database error occurred while deleting the book"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting book: {Message}", ex.Message);
                return StatusCode(500, ApiResponse<string>.FailureResponse("An error occurred while deleting the book"));
            }
        }
    }
}
