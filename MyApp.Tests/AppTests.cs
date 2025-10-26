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
    public void TopKFrequent_OrderedArray_ReturnsTopKFrequent()
    {
        int[] nums = [1, 1, 1, 2, 2, 3];

        int[] actual = App.TopKFrequent(nums, 2);

        Assert.Equal([1, 2], actual);
    }

    [Fact]
    public void TopKFrequent_UnorderedArray_ReturnsTopKFrequent()
    {
        int[] nums = [1, 2, 1, 2, 1, 2, 3, 1, 3, 2];

        int[] actual = App.TopKFrequent(nums, 2);

        Assert.Equal([1, 2], actual);
    }

    [Fact]
    public void TopKFrequent_SingleElementArray_ReturnsTheOnlyElement()
    {
        int[] nums = [1];

        int[] actual = App.TopKFrequent(nums, 1);

        Assert.Equal([1], actual);
    }
}
