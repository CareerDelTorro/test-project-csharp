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
    public void Hierarchy_PassEmployeesWithDepts_ConstructsTree()
    {
        // Arrange
        Tuple<string, List<string>> employee1 = new("Alice", ["BE", "ENG", "COMPANY"]);
        Tuple<string, List<string>> employee2 = new("Lisa", ["FE", "ENGG", "COMPANY"]);

        // Act
        Hierarchy hierarchy = new([employee1, employee2]);

        // Assert
        Assert.Equal("BE", hierarchy.Employees["Alice"].Dept.Name);
        Assert.Equal("FE", hierarchy.Employees["Lisa"].Dept.Name);
    }

    [Fact]
    public void CalculateCommonParent_PassEmployees_ReturnsCommonParent()
    {
        // Arrange
        string employee1 = "Alice";
        string employee2 = "Lisa";

        // Act
        Hierarchy hierarchy = new();
        string actualDept = hierarchy.CalculateCommonParent([employee1, employee2]);

        // Assert
        Assert.Equal("ENGG", actualDept);
    }
}
