namespace BookCatalog.Application.Interfaces
{
    using BookCatalog.Domain.Entities;

    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book); // Changed return type to Book
        Task SaveChangesAsync(); // Added SaveChanges method
    }
}
