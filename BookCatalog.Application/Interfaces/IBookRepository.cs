namespace BookCatalog.Application.Interfaces
{
    using BookCatalog.Domain.Entities;

    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task DeleteAsync(Book book);
        Task<Book> AddAsync(Book book); // Changed return type to Book
        Task UpdateAsync(Book book);
        Task SaveChangesAsync(); // Added SaveChanges method
    }
}
