using Anar.Services.Gateway;
using Anar.Services.Influx;
using Anar.Services.Locator;
using Anar.Services.Worker;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Logging.Testing;
using Moq;

namespace Anar.Tests.Services.Worker;

public sealed class DataProcessorTests
{
    private readonly Mock<IGatewayService> _gateway = new();
    private readonly Mock<IInfluxService> _influx = new();
    private readonly Mock<ILocatorService> _locator = new();
    private readonly FakeLogger<DataProcessor> _logger = new();

    private void Setup(IList<Inverter> results, IList<Location> locations)
    {
        _locator.Setup(x => x.Locations).Returns(locations);
        _gateway.Setup(x => x.GetInvertersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(results);
    }

    [Fact]
    public async Task ProcessData_WhenNoInverters_DoesNotWriteData()
    {
        // Arrange
        Setup([], []);

        // Act
        await new DataProcessor(
            _locator.Object,
            _gateway.Object,
            _influx.Object,
            _logger).ProcessDataAsync(CancellationToken.None);

        // Assert
        _influx.Verify(x => x.WritePointsAsync(
            It.IsAny<List<PointData>>(),
            It.IsAny<CancellationToken>()
        ), Times.Never);
    }

    [Fact]
    public async Task ProcessData_WhenInverters_WritesData()
    {
        // Arrange
        Setup(TestData.InverterResponse, []);

        // Act
        await new DataProcessor(
            _locator.Object,
            _gateway.Object,
            _influx.Object,
            _logger).ProcessDataAsync(CancellationToken.None);

        // Assert
        _influx.Verify(x =>
            x.WritePointsAsync(
                It.IsAny<List<PointData>>(),
                It.IsAny<CancellationToken>()
            ), Times.Once);
    }
}