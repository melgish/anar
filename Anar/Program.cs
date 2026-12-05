using Anar.Extensions;
using Anar.Services.Gateway;
using Anar.Services.Influx;
using Anar.Services.Locator;
using Anar.Services.Notify;
using Anar.Services.Worker;
using Microsoft.Extensions.Options;
using Serilog;
using System.IO.Abstractions;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Reflection;

// Use static log during startup to log any configuration warnings or errors.
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    AssemblyName name = Assembly.GetExecutingAssembly().GetName();
    Log.Information("{AssemblyName} v{Version}", name.Name, name.Version);

    HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
    builder.Configuration.AddDockerConfiguration();

    // Now that configuration is augmented add the real logger
    // using appsettings and services.
    builder.Services.AddSerilog((services, cfg) => cfg
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
    );

    builder.Services.AddSingleton(TimeProvider.System);

    // Notify
    // Notifications are optional, if not configured,
    // use a no-op implementation of the queue for consumers.
    if (!builder.Configuration.GetSection("Notify").Exists())
    {
        builder.Services.AddSingleton<INotifyQueue, NoOpNotifyQueue>();
    }
    else
    {
        builder.Services
            .AddSingleton<INotifyQueue, NotifyQueue>()
            .AddOptions<NotifyOptions>()
            .BindConfiguration("Notify")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services
            .AddHostedService<NotifyWorker>()
            .AddSingleton<INotifyProcessor, NotifyProcessor>()
            .AddSingleton<ISpamFilter, SpamFilter>()
            .AddHttpClient(nameof(NotifyProcessor), (sp, client) =>
            {
                NotifyOptions options = sp.GetRequiredService<IOptions<NotifyOptions>>().Value;
                client.BaseAddress = options.Uri;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Token);
            });
    }

    // Gateway
    builder.Services
        .AddSingleton<GatewayThumbprintValidator>()
        .AddSingleton<IGatewayService, GatewayService>()
        .AddHttpClient(nameof(GatewayService), (sp, client) =>
        {
            GatewayOptions options = sp.GetRequiredService<IOptions<GatewayOptions>>().Value;
            client.BaseAddress = new Uri(options.Uri, options.RequestPath);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Token);
        })
        .ConfigurePrimaryHttpMessageHandler(sp =>
        {
            GatewayThumbprintValidator validator = sp.GetRequiredService<GatewayThumbprintValidator>();
            return new HttpClientHandler { ServerCertificateCustomValidationCallback = validator.ValidateThumbprint };
        });

    builder.Services
        .AddOptions<GatewayOptions>()
        .BindConfiguration("Gateway")
        .ValidateDataAnnotations()
        .ValidateOnStart();

    // Influx
    builder.Services
        .AddSingleton<IInfluxDbClientFactory, InfluxDbClientFactory>()
        .AddSingleton<IInfluxService, InfluxService>()
        .AddOptions<InfluxOptions>()
        .BindConfiguration("Influx")
        .ValidateDataAnnotations()
        .ValidateOnStart();

    // Locator
    builder.Services
        .AddSingleton<ILocatorService, LocatorService>()
        .AddSingleton<IFileSystem, FileSystem>()
        .AddOptions<LocatorOptions>()
        .BindConfiguration("Locator")
        .ValidateDataAnnotations()
        .ValidateOnStart();

    // Worker
    builder.Services
        .AddHostedService<DataWorker>()
        .AddSingleton<IDataProcessor, DataProcessor>()
        .AddOptions<DataOptions>()
        .BindConfiguration("Worker")
        .ValidateDataAnnotations()
        .ValidateOnStart();

    IHost host = builder.Build();
    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}