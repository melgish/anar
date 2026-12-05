namespace Anar.Services.Gateway;

public class GatewayClientTests
{
    [Fact]
    public void ThumbprintMutator_ReplacesNonHexDigits()
    {
        // Arrange
        GatewayOptions options = new() { Thumbprint = "A1:b2:C3-d4-E5-f6-Gg-78-90" };

        // Act
        string thumbprint = options.Thumbprint;

        // Assert
        Assert.Equal("A1b2C3d4E5f67890", thumbprint);
    }
}