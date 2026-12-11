using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using LibraryTestTAR25;

namespace ShopTARpe25.LibraryTest
{
    public class ReaderTest : TestBase
    {
        [Fact]
        public async Task X7_AddReader()
        {
            // Arrange
            var dto = new ReaderDto
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            // Act
            var result = await Svc<IReaderServices>().Create(dto);
            var readers = await Svc<IReaderServices>().GetAll();

            // Assert
            Assert.Equal("Kati Kask", result.FullName);
            Assert.Equal("kati.kask@example.test", result.Email);
            Assert.Contains(readers, x => x.Id == result.Id);
        }
    }
}
