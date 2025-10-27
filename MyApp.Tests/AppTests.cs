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
    public void RecordTime_MultipleDrivers_ReturnsDriverTimes()
    {
        // Arrange
        string driver1 = "driver1";
        string driver2 = "driver2";
        float driver1lap1 = 0.2f;
        float driver2lap1 = 0.5f;

        // Act
        App.RecordLap(driver1, driver1lap1);
        App.RecordLap(driver2, driver2lap1);

        // Assert
        Assert.Equal(true, App.DriverTimes.ContainsKey(driver1));
        Assert.Equal([0.2f], App.DriverTimes[driver1]);
        Assert.Equal(true, App.DriverTimes.ContainsKey(driver2));
        Assert.Equal([0.5f], App.DriverTimes[driver2]);
    }

    [Fact]
    public void RecordTime_MultipleDriversLaps_ReturnsCorrectLapHero()
    {
        // Arrange


        // Act
        App.RecordLap("Driver1", 100);
        App.RecordLap("Driver2", 90);
        App.RecordLap("Driver3", 70);
        App.RecordLap("Driver1", 110);
        App.RecordLap("Driver2", 95);
        App.RecordLap("Driver3", 50);


        // Assert
        Assert.Equal("Driver3", App.CalculateLastLapHero().Item1);
        Assert.Equal(20f, App.CalculateLastLapHero().Item2);
    }

}
