namespace BookCatalog.Infrastructure.Repositories
{
    using BookCatalog.Application.Interfaces;
    using BookCatalog.Domain.Entities;
    using BookCatalog.Infrastructure.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using sun.java2d.loops;

    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BookRepository> _logger;

        public BookRepository(ApplicationDbContext context, ILogger<BookRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            try
            {
                return await _context.Books.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books from database");
                throw;
            }
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Books.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID {BookId}", id);
                throw;
            }
        }

        public async Task<Book> AddAsync(Book book)
        {
            try
            {
                _logger.LogInformation("Adding book to database: Title='{Title}', Author='{Author}'",
                    book.Title, book.Author);

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully added book with ID {BookId}", book.Id);
                return book;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database update error adding book: {Message}. Inner: {InnerMessage}",
                    dbEx.Message, dbEx.InnerException?.Message ?? "No inner exception");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error adding book: {Message}", ex.Message);
                throw;
            }
        }
        public async Task UpdateAsync(Book book)
        {
            try
            {
                _context.Books.Update(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully updated book with ID {BookId}", book.Id);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database update error for book ID {BookId}", book.Id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating book ID {BookId}: {Message}", book.Id, ex.Message);
                throw;
            }
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            try
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted book with ID {BookId}", book.Id);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database update error deleting book with ID {BookId}", book.Id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting book with ID {BookId}: {Message}", book.Id, ex.Message);
                throw;
            }
        }
    }
}
