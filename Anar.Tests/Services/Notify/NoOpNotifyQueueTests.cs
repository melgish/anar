using Anar.Services.Notify;

namespace Anar.Tests.Services.Notify;

public class NoOpNotifyQueueTests
{
    [Fact]
    public void Enqueue_DoesNotEnqueue()
    {
        // Arrange
        NoOpNotifyQueue queue = new();

        // Act
        queue.Enqueue(new SimpleAlert("Test message"));
        queue.Enqueue(new ThumbprintAlert("expected", "actual"));

        // Assert
        Assert.False(queue.TryDequeue(out Alert? alert));
        Assert.Null(alert);
    }
}