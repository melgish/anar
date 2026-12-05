using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace Anar.Tests.Services;

internal static class BackgroundServiceExtensions
{
    /// <summary>
    ///     Invoke the ExecuteAsync method on a BackgroundService using reflection.
    /// </summary>
    /// <param name="service"></param>
    /// <param name="stoppingToken"></param>
    /// <returns></returns>
    public static Task InvokeExecuteAsync(
        this BackgroundService service,
        CancellationToken stoppingToken
    )
    {
        if (service
                .GetType()
                .GetMethod("ExecuteAsync", BindingFlags.Instance | BindingFlags.NonPublic) is not { } methodInfo)
        {
            throw new InvalidOperationException("Background Service does not implement ExecuteAsync.");
        }

        return (Task)methodInfo.Invoke(service, [stoppingToken])!;
    }
}