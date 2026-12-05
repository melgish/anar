using Anar.Services.Gateway;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace Anar.Tests.Services.Gateway;

public class GatewayTokenInspectorTests
{
    private string CreateToken(object payload)
    {
        string payloadJson = JsonSerializer.Serialize(payload);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payloadJson);
        string base64Payload = Convert.ToBase64String(payloadBytes);
        return $"header.{base64Payload}.signature";
    }

    private IOptions<GatewayOptions> CreateOptions(DateTimeOffset expirationDate)
    {
        // Create a fake token using the expiration date.
        string token = CreateToken(new { exp = expirationDate.ToUnixTimeSeconds() });
        return Options.Create<GatewayOptions>(new GatewayOptions { Token = token });
        ;
    }


    [Fact]
    public void GetLifetimeRemaining_WhenTokenIsExpired_ReturnsNegativeTimeSpan()
    {
        // Arrange
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IOptions<GatewayOptions> options = CreateOptions(now.AddDays(-1.1));
        TestTimeProvider timeProvider = new() { Now = now };
        GatewayTokenInspector inspector = new(options, timeProvider);

        // Act
        TimeSpan result = inspector.GetLifetimeRemaining();

        // Assert
        Assert.True(result.Days < 0);
    }

    [Fact]
    public void GetLifetimeRemaining_WhenTokenIsNotExpired_ReturnsPositiveTimeSpan()
    {
        // Arrange
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IOptions<GatewayOptions> options = CreateOptions(now.AddDays(1.1));
        TestTimeProvider timeProvider = new() { Now = now };
        GatewayTokenInspector inspector = new(options, timeProvider);

        // Act
        TimeSpan result = inspector.GetLifetimeRemaining();

        // Assert
        Assert.True(result.Days > 0);
    }

    [Fact]
    public void GetLifetimeRemaining_WhenTokenIsNotValid_ReturnsNegativeTimeSpan()
    {
        // Arrange
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IOptions<GatewayOptions> options = Options.Create<GatewayOptions>(new GatewayOptions { Token = "abc.def.gji" });
        TestTimeProvider timeProvider = new() { Now = now };
        GatewayTokenInspector inspector = new(options, timeProvider);

        // Act
        TimeSpan result = inspector.GetLifetimeRemaining();

        // Assert
        Assert.True(result.Days < 0);
    }

    [Fact]
    public void GetLifetimeRemaining_WhenTokenIsNullOrEmpty_ReturnsNegativeTimeSpan()
    {
        // Arrange
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IOptions<GatewayOptions> options = Options.Create<GatewayOptions>(new GatewayOptions { Token = null! });
        TestTimeProvider timeProvider = new() { Now = now };
        GatewayTokenInspector inspector = new(options, timeProvider);

        // Act
        TimeSpan result = inspector.GetLifetimeRemaining();

        // Assert
        Assert.True(result.Days < 0);
    }

    [Fact]
    public void GetLifetimeRemaining_WhenTokenDoesNotHaveExp_ReturnsNegativeTimeSpan()
    {
        // Arrange
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IOptions<GatewayOptions> options = Options.Create<GatewayOptions>(new GatewayOptions
        {
            Token = CreateToken(new { iat = now.ToUnixTimeSeconds() })
        });
        TestTimeProvider timeProvider = new() { Now = now };
        GatewayTokenInspector inspector = new(options, timeProvider);

        // Act
        TimeSpan result = inspector.GetLifetimeRemaining();

        // Assert
        Assert.True(result.Days < 0);
    }
}