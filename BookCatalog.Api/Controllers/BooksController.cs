using BookCatalog.Application.DTOs;
using BookCatalog.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> Get()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }
        [HttpPost]
        public async Task<ActionResult<BookDto>> Post([FromBody] CreateBookDto dto)
        {
            if (dto == null)
                return BadRequest();

            var createdBook = await _bookService.CreateAsync(dto);

            return CreatedAtAction(nameof(Get), new { id = createdBook.Id }, createdBook);
        }
    }

}
