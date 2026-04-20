using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAlex.Services;

namespace OpenAlex;

public class Application(
    IOptions<WorksDownloaderOptions> options,
    WorksDownloaderFactory downloaderFactory,
    ILogger<Application> logger)
{
    private readonly WorksDownloaderOptions options = options.Value;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var downloader = downloaderFactory.Create(options.DownloaderType);
        var stopwatch = Stopwatch.StartNew();
        await downloader.DownloadWorksAsync(options.NumberOfPages, cancellationToken);
        stopwatch.Stop();
        logger.LogInformation($"Elapsed time: {stopwatch.ElapsedMilliseconds:###,###}ms");
    }
}