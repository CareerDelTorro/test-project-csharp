namespace MyApp.Tests;

using MyApp;

public class AppTests
{
    [Fact]
    public void AddNumbers_TwoPositiveIntegers_ReturnsSum()
    {
        // Arrange
        int a = 5;
        int b = 12;

        // Act
        int result = App.AddNumbers(a, b);

        // Assert
        Assert.Equal(17, result);
    }
}
