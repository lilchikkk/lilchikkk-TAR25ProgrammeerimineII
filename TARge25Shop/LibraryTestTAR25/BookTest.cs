using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using LibraryTestTAR25;

namespace ShopTARpe25.LibraryTest
{
    public class BookTest : TestBase
    {
        [Fact]
        public async Task X1_AddBook()
        {
            // Arrange
            var dto = new BookDto
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020
            };

            // Act
            var result = await Svc<IBookServices>().Create(dto);

            // Assert
            Assert.Equal("Tarkvara testimine", result.Title);
            Assert.True(result.IsAvailable);
        }

        [Fact]
        public async Task X2_GetBooksByYear()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();

            context.Books.AddRange(
                new Book { Id = Guid.NewGuid(), Title = "Tarkvara testimine", Author = "Mari Tamm", PublishedYear = 2020, IsAvailable = true },
                new Book { Id = Guid.NewGuid(), Title = "Andmebaaside alused", Author = "Jaan Kask", PublishedYear = 2010, IsAvailable = false },
                new Book { Id = Guid.NewGuid(), Title = "Veebirakendused", Author = "Liis Saar", PublishedYear = 2020, IsAvailable = true }
            );

            await context.SaveChangesAsync();

            // Act
            var result = await Svc<IBookServices>().GetByYear(2020);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Title == "Tarkvara testimine");
            Assert.Contains(result, x => x.Title == "Veebirakendused");
            Assert.DoesNotContain(result, x => x.Title == "Andmebaaside alused");
        }

        [Fact]
        public async Task X3_GetBookByTitle()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();

            context.Books.Add(new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            });

            await context.SaveChangesAsync();

            // Act
            var result = await Svc<IBookServices>().GetByTitle("Andmebaaside alused");
            var missing = await Svc<IBookServices>().GetByTitle("Puuduv raamat");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Andmebaaside alused", result.Title);
            Assert.Null(missing);
        }

        [Fact]
        public async Task X5_UpdateBookTitle()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();

            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Vana pealkiri",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            context.Books.Add(book);
            await context.SaveChangesAsync();

            // Act
            var result = await Svc<IBookServices>()
                .UpdateTitle(book.Id, "Uus pealkiri");

            // Assert
            Assert.Equal("Uus pealkiri", result.Title);
        }

        [Fact]
        public async Task X8_DeleteBookRules()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();

            var borrowedBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            var freeBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };

            context.Books.AddRange(borrowedBook, freeBook);

            context.Loans.Add(new Loan
            {
                Id = Guid.NewGuid(),
                BookId = borrowedBook.Id,
                ReaderId = Guid.NewGuid(),
                LoanDate = DateTime.Now,
                ReturnDate = null
            });

            await context.SaveChangesAsync();

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => Svc<IBookServices>().Delete(borrowedBook.Id));

            var deleted = await Svc<IBookServices>().Delete(freeBook.Id);

            // Assert
            Assert.Equal("Book is currently borrowed, cannot delete.", exception.Message);
            Assert.NotNull(await context.Books.FindAsync(borrowedBook.Id));
            Assert.Null(await context.Books.FindAsync(freeBook.Id));
            Assert.NotNull(deleted);
        }
    }
}
