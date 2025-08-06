namespace BookCatalog.Application.Interfaces
{
    using BookCatalog.Application.DTOs;

    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<BookDto?> GetBookByIdAsync(int id);
        Task<BookDto> CreateAsync(CreateBookDto dto);
        Task<BookDto> UpdateAsync(int id, UpdateBookDto dto);
        Task<BookDto> DeleteAsync(int id);
       

    }
}
