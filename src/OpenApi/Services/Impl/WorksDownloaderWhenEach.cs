using OpenAlex.Model;

namespace OpenAlex.Services;

public class WorksDownloaderWhenEach(IApiClient client, IWorksHandler handler)
    : WorksDownloader(client, handler)
{
    public override async Task DownloadWorksAsync(int pages, CancellationToken cancellationToken)
    {
        var tasks = new Task<WorksPage>[pages];
        for (var page = 0; page < pages; ++page)
        {
            tasks[page] = DownloadPageAsync(page + 1, cancellationToken);
        }
        await foreach (var task in Task.WhenEach(tasks).WithCancellation(cancellationToken))
        {
            var worksPage = await task;
            await Handler.HandleAsync(worksPage, cancellationToken);
        }
    }
}