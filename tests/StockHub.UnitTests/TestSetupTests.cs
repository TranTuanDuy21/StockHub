using Moq;
using Xunit;

namespace StockHub.UnitTests;

public interface IStockQuantityReader
{
    int GetQuantity(int productId);
}

public class TestSetupTests
{
    [Fact]
    public void MockRepository_ShouldReturnExpectedQuantity()
    {
        // Arrange
        var mockRepository = new Mock<IStockQuantityReader>();

        mockRepository
            .Setup(x => x.GetQuantity(1))
            .Returns(100);

        // Act
        int quantity = mockRepository.Object.GetQuantity(1);

        // Assert
        Assert.Equal(100, quantity);

        mockRepository.Verify(
            x => x.GetQuantity(1),
            Times.Once);
    }
}