using Anar.Services.Worker;

namespace Anar.Tests.Services.Worker;

public sealed class TotalsTests
{
    [Fact]
    public void ToPointData_ShouldReturnPointData()
    {
        // Act
        string result = TestData.Totals.ToPointData().ToLineProtocol();

        // Assert
        Assert.Equal(TestData.TotalsLine, result);
    }

    [Fact]
    public void ToPointData_WhenLocationIsUnknown_ShouldReturnPointData()
    {
        // Arrange
        Totals totals = Totals.FromReadings(TestData.Readings);

        // Assert
        Assert.Equal(TestData.Totals, totals);
    }
}