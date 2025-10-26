namespace MyApp.Tests;

using MyApp;
using Xunit.Abstractions;

public class AppTests(ITestOutputHelper output)
{
    /*
    *Input: intervals = [[1,3],[2,6],[8,10],[15,18]]
    Output: [[1,6],[8,10],[15,18]]
    Explanation: Since intervals [1,3] and [2,6] overlap, merge them into [1,6].
    Example 2:

    Input: intervals = [[1,4],[4,5]]
    Output: [[1,5]]
    Explanation: Intervals [1,4] and [4,5] are considered overlapping.
    Example 3:

    Input: intervals = [[4,7],[1,4]]
    Output: [[1,7]]
    Explanation: Intervals [1,4] and [4,7] are considered overlapping.
    */

    [Fact]
    public void MergeIntervals_OverlappingIntervals_ReturnsMergedIntervals()
    {
        // Arrange
        int[][] intervals =
        [
            [1, 3],
            [2, 6],
            [8, 10],
            [15, 18]
        ];

        int[][] expected =
        [
            [1, 6],
            [8, 10],
            [15, 18]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MergeIntervals_AdjacentIntervals_ReturnsMergedIntervals()
    {
        // Arrange
        int[][] intervals =
        [
            [1, 4],
            [4, 5]
        ];

        int[][] expected =
        [
            [1, 5]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MergeIntervals_UnsortedIntervals_ReturnsMergedIntervals()
    {
        // Arrange
        int[][] intervals =
        [
            [4, 7],
            [1, 4]
        ];

        int[][] expected =
        [
            [1, 7]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MergeIntervals_SingleInterval_ReturnsSameInterval()
    {
        // Arrange
        int[][] intervals =
        [
            [4, 7]
        ];

        int[][] expected =
        [
            [4, 7]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MergeIntervals_OverlappingSimilarIntervals_ReturnsMergedIntervals()
    {
        // Arrange
        int[][] intervals =
        [
            [1, 4],
            [0, 4]
        ];

        int[][] expected =
        [
            [0, 4]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MergeIntervals_OverlappingSimilarIntervals2_ReturnsMergedIntervals()
    {
        // Arrange
        int[][] intervals =
        [
            [0, 2],
            [0, 7],
            [0, 9]
        ];

        int[][] expected =
        [
            [0, 9]
        ];

        // Act
        int[][] result = App.MergeIntervals(intervals);

        // Assert
        Assert.Equal(expected, result);
    }
}
