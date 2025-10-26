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

    [Fact]
    public void ClosestValue_RegularTree_ReturnsClosestValue()
    {
        TreeNode root = new()
        {
            val = 4,
            left = new TreeNode
            {
                val = 2,
                left = new TreeNode
                {
                    val = 1,
                },
                right = new TreeNode
                {
                    val = 3,
                }
            },
            right = new TreeNode { val = 5 }
        };

        int actual = App.ClosestValue(root, 3.714286);

        Assert.Equal(4, actual);
    }

    [Fact]
    public void ClosestValue_SingleNodeTree_ReturnsTheOnlyValue()
    {
        TreeNode root = new()
        {
            val = 1
        };

        int actual = App.ClosestValue(root, 4.428571);

        Assert.Equal(1, actual);
    }
}
