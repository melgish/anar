using Anar.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.VisualStudio.TestPlatform.PlatformAbstractions;
using System.Reflection;

namespace Anar.Tests.Extensions;

public sealed class DockerExtensionsTests
{
    [Fact]
    public void AddDockerConfiguration_WhenEnvironmentIsNotSet_DoesNotAdd()
    {
        Environment.SetEnvironmentVariable(DockerExtensions.APP_SETTINGS_DOCKER, null);
        ConfigurationManager manager = new ConfigurationManager().AddDockerConfiguration();

        Assert.NotNull(manager);
        Assert.Empty(manager.Sources.OfType<JsonConfigurationSource>());
    }

    [Fact]
    public void AddDockerConfiguration_WhenFileDoesNotExist_DoesNotAdd()
    {
        Environment.SetEnvironmentVariable(DockerExtensions.APP_SETTINGS_DOCKER, @"A:\settings.json");
        ConfigurationManager manager = new ConfigurationManager().AddDockerConfiguration();

        Assert.NotNull(manager);
        Assert.Empty(manager.Sources.OfType<JsonConfigurationSource>());
    }

    [Fact]
    public void AddDockerConfiguration_WhenFileDoesNotExist_Adds()
    {
        string dll = Assembly.GetExecutingAssembly().GetAssemblyLocation();
        string path = Path.Join(Path.GetDirectoryName(dll), "appsettings.json");

        Environment.SetEnvironmentVariable(DockerExtensions.APP_SETTINGS_DOCKER, path);
        ConfigurationManager manager = new();
        // Intentionally adding same file twice to cover Select(e => e.Index + 1)
        manager.AddJsonFile(path, true, false);
        manager.AddDockerConfiguration();

        Assert.NotNull(manager);
        Assert.Equal(2, manager.Sources.OfType<JsonConfigurationSource>().Count());
    }
}