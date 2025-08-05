namespace BookCatalog.Application.Interfaces
{
    using BookCatalog.Application.DTOs;

    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<BookDto?> GetBookByIdAsync(int id);
        Task AddBookAsync(BookDto bookDto);
        Task<BookDto> CreateAsync(CreateBookDto dto);
        
    }
}
