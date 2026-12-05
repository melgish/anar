using Anar.Services.Influx;
using InfluxDB.Client;

namespace Anar.Tests.Services.Influx;

public sealed class InfluxDbClientFactoryTests
{
    [Fact]
    public void CreateClient_WhenCalled_ShouldReturnClient()
    {
        // Arrange
        InfluxDbClientFactory factory = new();

        // Act
        IInfluxDBClient client = factory.CreateClient(new Uri("http://localhost:8086"), "token");

        // Assert
        Assert.NotNull(client);
    }
}