//using BookCatalog.Api.Controllers;
//using BookCatalog.Application.DTOs;
//using BookCatalog.Application.Interfaces;
//using FluentAssertions;
//using Microsoft.AspNetCore.Mvc;
//using Moq;
//using NUnit.Framework;

//namespace BookCatalog.Tests
//{
//    [TestFixture]
//    public class BooksControllerTests
//    {
//        private Mock<IBookService> _mockBookService;
//        private BooksController _controller;

//        [SetUp]
//        public void SetUp()
//        {
//            // Arrange - Set up our mocks (fake dependencies) before each test
//            _mockBookService = new Mock<IBookService>();
//            _controller = new BooksController(_mockBookService.Object);
//        }

//        [Test]
//        public async Task Get_ReturnsOkResult_WithListOfBooks()
//        {
//            // Arrange - Create test data (using Guid for Id)
//            var expectedBooks = new List<BookDto>
//            {
//                new BookDto
//                {
//                    //Id = Guid.NewGuid(),
//                    Title = "Test Book 1",
//                    Author = "Test Author 1",
//                    YearPublished = 2020,
//                    Genre = "Fiction"
//                },
//                new BookDto
//                {
//                    //Id = Guid.NewGuid(),
//                    Title = "Test Book 2",
//                    Author = "Test Author 2",
//                    YearPublished = 2021,
//                    Genre = "Non-Fiction"
//                }
//            };

//            // Tell our mock service what to return when GetAllBooksAsync() is called
//            _mockBookService.Setup(service => service.GetAllBooksAsync())
//                           .ReturnsAsync(expectedBooks);

//            // Act - Call the method we're testing
//            var result = await _controller.Get();

//            // Assert - Check that we got what we expected
//            result.Result.Should().BeOfType<OkObjectResult>();
//            var okResult = result.Result as OkObjectResult;
//            okResult!.Value.Should().BeEquivalentTo(expectedBooks);
//        }

//        [Test]
//        public async Task Get_WhenNoBooksExist_ReturnsOkWithEmptyList()
//        {
//            // Arrange - Mock returns empty list
//            var emptyBooks = new List<BookDto>();
//            _mockBookService.Setup(service => service.GetAllBooksAsync())
//                           .ReturnsAsync(emptyBooks);

//            // Act
//            var result = await _controller.Get();

//            // Assert
//            result.Result.Should().BeOfType<OkObjectResult>();
//            var okResult = result.Result as OkObjectResult;
//            okResult!.Value.Should().BeEquivalentTo(emptyBooks);
//        }

//        [Test]
//        public async Task Post_WithValidDto_ReturnsCreatedAtAction()
//        {
//            // Arrange - CreateBookDto only has Title, Author, YearPublished
//            var createDto = new CreateBookDto
//            {
//                Title = "New Book",
//                Author = "New Author",
//                YearPublished = 2023
//            };

//            var createdBook = new BookDto
//            {
//                //Id = Guid.NewGuid(),
//                Title = createDto.Title,
//                Author = createDto.Author,
//                YearPublished = createDto.YearPublished,
//                Genre = "Default Genre"  // BookDto has Genre, but CreateBookDto doesn't
//            };

//            _mockBookService.Setup(service => service.CreateAsync(createDto))
//                           .ReturnsAsync(createdBook);

//            // Act
//            var result = await _controller.Post(createDto);

//            // Assert
//            result.Result.Should().BeOfType<CreatedAtActionResult>();
//            var createdResult = result.Result as CreatedAtActionResult;
//            createdResult!.Value.Should().BeEquivalentTo(createdBook);
//            createdResult.ActionName.Should().Be(nameof(BooksController.Get));
//        }

//        [Test]
//        public async Task Post_WithNullDto_ReturnsBadRequest()
//        {
//            // Act
//            var result = await _controller.Post(null!);

//            // Assert
//            result.Result.Should().BeOfType<BadRequestResult>();
//        }

//        [Test]
//        public async Task Post_VerifyServiceMethodCalled()
//        {
//            // Arrange
//            var createDto = new CreateBookDto
//            {
//                Title = "Test Book",
//                Author = "Test Author",
//                YearPublished = 2023
//            };

//            var createdBook = new BookDto
//            {
//                //Id = Guid.NewGuid(),
//                Title = "Test Book",
//                Author = "Test Author",
//                YearPublished = 2023,
//                Genre = "Fiction"
//            };
//            _mockBookService.Setup(service => service.CreateAsync(createDto))
//                           .ReturnsAsync(createdBook);

//            // Act
//            await _controller.Post(createDto);

//            // Assert - Verify the service method was called with correct parameters
//            _mockBookService.Verify(service => service.CreateAsync(createDto), Times.Once);
//        }
//    }
//}