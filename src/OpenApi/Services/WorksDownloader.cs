using System.Diagnostics;

namespace OpenAlex.Services;

public abstract class WorksDownloader(IApiClient client, IWorksHandler handler) : IWorksDownloader
{
    protected readonly int WORKS_PER_PAGE = 100;

    protected readonly IApiClient Client = client;
    protected readonly IWorksHandler Handler = handler;

    public abstract Task DownloadWorksAsync(int pages, CancellationToken cancellationToken);

    protected async Task<WorksPage> DownloadPageAsync(int page, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var response = await Client.FindWorksAsync(page, WORKS_PER_PAGE, cancellationToken);
        stopwatch.Stop();
        return new WorksPage(page, response?.Results, stopwatch.Elapsed);
    }
}