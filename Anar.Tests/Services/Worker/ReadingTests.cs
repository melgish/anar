using Anar.Services.Gateway;
using Anar.Services.Locator;
using Anar.Services.Worker;

namespace Anar.Tests.Services.Worker;

public sealed class ReadingTests
{
    [Fact]
    public void ToPointData_WhenLocationIsKnown_ShouldReturnPointData()
    {
        // Arrange
        Location location = new("123", "Array 1", 180);
        Inverter inverter = new() { SerialNumber = "123", LastReportDate = 17123450, LastReportWatts = 1000 };

        Reading reading = new(inverter, location);

        // Act
        string result = reading.ToPointData().ToLineProtocol();

        // Assert
        Assert.Equal(@"inverter,arrayName=Array\ 1,facing=south,serialNumber=123 watts=1000i 17123450", result);
    }

    [Fact]
    public void ToPointData_WhenLocationIsUnknown_ShouldReturnPointData()
    {
        // Arrange
        Inverter inverter = new() { SerialNumber = "123", LastReportDate = 17123450, LastReportWatts = 1000 };
        Reading reading = new(inverter, null);

        // Act
        string result = reading.ToPointData().ToLineProtocol();

        // Assert
        Assert.Equal(@"inverter,serialNumber=123 watts=1000i 17123450", result);
    }
}