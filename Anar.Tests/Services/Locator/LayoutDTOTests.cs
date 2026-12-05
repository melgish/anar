using Anar.Tests;

namespace Anar.Services.Locator.Tests;

public class LayoutDTOTests
{
    [Fact]
    public void ToLocations_ConvertsAllLocations()
    {
        LayoutDTO source = TestData.LayoutFileData;

        List<Location> result = source.ToLocations().ToList();

        // Assert
        Assert.Equal(TestData.LayoutFileLocations, result);
    }
}