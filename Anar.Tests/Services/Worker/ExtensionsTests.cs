using Anar.Services.Worker;

namespace Anar.Tests.Services.Worker;

public sealed class ExtensionsTests
{
    [Fact]
    public void When_WhenPredicateIsTrue_ShouldApplyAction()
    {
        // Arrange
        Point point = new(0, 1);

        // Act
        Point result = point.When(p => p.X == 0, p => new Point(p.X + 1, p.Y));

        // Assert
        Assert.Equal(new Point(1, 1), result);
    }

    [Fact]
    public void When_WhenPredicateIsFalse_ShouldNotApplyAction()
    {
        // Arrange
        // Arrange
        Point point = new(0, 1);

        // Act
        Point result = point.When(p => p.X != 0, p => new Point(p.X + 1, p.Y));

        // Assert
        Assert.Equal(new Point(0, 1), result);
    }

    private sealed record Point(int X, int Y);
}