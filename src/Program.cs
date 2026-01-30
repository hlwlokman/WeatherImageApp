using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeatherImageApp.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        // Add Application Insights
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        
        // Add HTTP client
        services.AddHttpClient();
        
        // Register our services (Dependency Injection)
        services.AddSingleton<IStorageService, StorageService>();
        services.AddSingleton<IWeatherService, WeatherService>();
    })
    .Build();

host.Run();