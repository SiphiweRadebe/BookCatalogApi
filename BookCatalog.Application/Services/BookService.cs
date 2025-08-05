namespace BookCatalog.Application.Services
{
    using AutoMapper;
    using BookCatalog.Application.DTOs;
    using BookCatalog.Application.Interfaces;
    using BookCatalog.Domain.Entities;

    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return _mapper.Map<BookDto?>(book);
        }

        public async Task AddBookAsync(BookDto bookDto)
        {
            var book = _mapper.Map<Book>(bookDto);
            await _bookRepository.AddAsync(book);
        }

        public Task CreateAsync(CreateBookDto dto)
        {
            throw new NotImplementedException();
        }

        Task<BookDto> IBookService.CreateAsync(CreateBookDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
