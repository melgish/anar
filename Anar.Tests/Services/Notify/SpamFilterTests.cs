using Anar.Services.Notify;
using Microsoft.Extensions.Options;

namespace Anar.Tests.Services.Notify;

public class SpamFilterTests
{
    private readonly IOptions<NotifyOptions> _options = Options.Create<NotifyOptions>(new NotifyOptions());
    private readonly TestTimeProvider _timeProvider = new();

    private SpamFilter Setup()
    {
        return new SpamFilter(_timeProvider, _options);
    }

    [Fact]
    public void IsOkToSend_ReturnsTrue_WhenAlertIsNotInDictionary()
    {
        // Arrange
        SpamFilter spamFilter = Setup();

        // Act
        bool result = spamFilter.IsOkToSend(new SimpleAlert("test"));

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsOkToSend_ReturnsFalse_WhenAlertIsInDictionary()
    {
        // Arrange
        SpamFilter spamFilter = Setup();

        // Act
        spamFilter.IsOkToSend(new SimpleAlert("test"));
        bool result = spamFilter.IsOkToSend(new SimpleAlert("test"));

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsOkToSend_ReturnsTrue_WhenAlertIsInDictionaryButExpired()
    {
        // Arrange
        SpamFilter spamFilter = Setup();
        _timeProvider.SetTwoDaysAgo();
        spamFilter.IsOkToSend(new SimpleAlert("test"));
        _timeProvider.SetNow();

        // Act
        bool result = spamFilter.IsOkToSend(new SimpleAlert("test"));

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void FlushExpired_RemovesExpiredAlerts()
    {
        // Arrange
        SpamFilter spamFilter = Setup();
        _timeProvider.SetTwoDaysAgo();
        spamFilter.IsOkToSend(new SimpleAlert("test"));
        spamFilter.IsOkToSend(new ThumbprintAlert("expected", "actual"));
        spamFilter.IsOkToSend(new SimpleAlert("other"));
        _timeProvider.SetNow();

        // Act
        spamFilter.IsOkToSend(new SimpleAlert("other"));
        spamFilter.FlushExpired();

        // Assert
        Assert.Equal(1, spamFilter.Count);
    }
}