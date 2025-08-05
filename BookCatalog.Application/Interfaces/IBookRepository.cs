namespace BookCatalog.Application.Interfaces
{
    using BookCatalog.Domain.Entities;

    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
    }
}
