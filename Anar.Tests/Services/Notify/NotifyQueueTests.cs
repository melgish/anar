using Anar.Services.Notify;

namespace Anar.Tests.Services.Notify;

public class NotifyQueueTests
{
    [Fact]
    public void Enqueue_AddsItems()
    {
        // Arrange
        NotifyQueue queue = new();

        // Act
        queue.Enqueue(new SimpleAlert("test message"));
        queue.Enqueue(new ThumbprintAlert("expected", "actual"));

        Alert? alert = null;

        // Assert
        Assert.True(queue.TryDequeue(out alert));
        Assert.IsType<SimpleAlert>(alert);

        Assert.True(queue.TryDequeue(out alert));
        Assert.IsType<ThumbprintAlert>(alert);

        Assert.False(queue.TryDequeue(out alert));
    }
}