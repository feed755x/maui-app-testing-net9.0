namespace maui.app;

public class UnitTest1
{
    [Fact]
    public void PassingTest()
    {
        // Arrange
        int expected = 4;
        
        // Act
        int result = 2 + 2;
        
        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(5, 5, 10)]
    [InlineData(10, -5, 5)]
    public void AdditionTheoryTest(int a, int b, int expected)
    {
        // Arrange & Act
        int result = a + b;
        
        // Assert
        Assert.Equal(expected, result);
    }
}