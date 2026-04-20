using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAlex.Services;

namespace OpenAlex;

public static class Program 
{
    public static async Task Main(string[] args)
    {
        var hostBuilder = Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                services.AddOptions<WorksDownloaderOptions>().BindConfiguration(WorksDownloaderOptions.SectionName);
                services.AddTransient<IApiClient, ApiClient>();
                services.AddTransient<IWorksHandler, WorksHandler>();
                services.AddTransient<WorksDownloaderFactory>();
                services.AddSingleton<Application>();
            });
        var host = hostBuilder.Build();
        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;
        await host.Services.GetRequiredService<Application>().RunAsync(cancellationToken);
    }
}
