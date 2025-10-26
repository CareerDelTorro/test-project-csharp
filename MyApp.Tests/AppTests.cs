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

    /*
    *Input: times = [[2,1,1],[2,3,1],[3,4,1]], n = 4, k = 2
    Output: 2
    Example 2:

    Input: times = [[1,2,1]], n = 2, k = 1
    Output: 1
    Example 3:

    Input: times = [[1,2,1]], n = 2, k = 2
    Output: -1
    */

    [Fact]
    public void NetworkDelayTimes_MultipleEdges_ReturnsMinPath()
    {
        int[][] times = [
            [2,1,1],
            [2,3,1],
            [3,4,1],
        ];

        int actual = App.NetworkDelayTimes(times, 4, 2);

        Assert.Equal(2, actual);
    }

    [Fact]
    public void NetworkDelayTimes_SingleEdge_ReturnsMinPath()
    {
        int[][] times = [
            [1,2,1],
        ];

        int actual = App.NetworkDelayTimes(times, 2, 1);

        Assert.Equal(1, actual);
    }

    [Fact]
    public void NetworkDelayTimes_NoPath_ReturnsNoPath()
    {
        int[][] times = [
            [1,2,1],
        ];

        int actual = App.NetworkDelayTimes(times, 2, 2);

        Assert.Equal(-1, actual);
    }
}
