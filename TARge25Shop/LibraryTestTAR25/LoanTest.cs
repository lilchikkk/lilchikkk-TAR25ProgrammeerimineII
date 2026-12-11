
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using LibraryTestTAR25;

namespace ShopTARpe25.LibraryTest
{
    public class LoanTest : TestBase
    {
        [Fact]
        public async Task X4_GetActiveLoans()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();
            var readerId = Guid.NewGuid();

            var activeBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            var returnedBook = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Vana raamat",
                Author = "Mari Tamm",
                PublishedYear = 2015,
                IsAvailable = true
            };

            context.Books.AddRange(activeBook, returnedBook);

            context.Loans.AddRange(
                new Loan
                {
                    Id = Guid.NewGuid(),
                    BookId = activeBook.Id,
                    ReaderId = readerId,
                    LoanDate = DateTime.Now,
                    ReturnDate = null
                },
                new Loan
                {
                    Id = Guid.NewGuid(),
                    BookId = returnedBook.Id,
                    ReaderId = readerId,
                    LoanDate = DateTime.Now,
                    ReturnDate = DateTime.Now
                }
            );

            await context.SaveChangesAsync();

            // Act
            var result = await Svc<ILoanServices>().GetActiveLoans();

            // Assert
            Assert.Single(result);
            Assert.Equal(activeBook.Id, result[0].BookId);
            Assert.Null(result[0].ReturnDate);
        }

        [Fact]
        public async Task X6_ReturnBook()
        {
            // Arrange
            var context = Svc<TARge25ShopContext>();

            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            context.Books.Add(book);

            context.Loans.Add(new Loan
            {
                Id = Guid.NewGuid(),
                BookId = book.Id,
                ReaderId = Guid.NewGuid(),
                LoanDate = DateTime.Now,
                ReturnDate = null
            });

            await context.SaveChangesAsync();

            // Act
            var result = await Svc<ILoanServices>().Return(book.Id);

            // Assert
            Assert.NotNull(result.ReturnDate);
            Assert.True(result.Book.IsAvailable);
        }
    }
}
