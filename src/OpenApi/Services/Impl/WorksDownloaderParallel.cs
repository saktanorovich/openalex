using System.Threading.Channels;
using OpenAlex.Model;

namespace OpenAlex.Services;

public class WorksDownloaderParallel(IApiClient client, IWorksHandler handler) 
    : WorksDownloader(client, handler)
{
    public override async Task DownloadWorksAsync(int pages, CancellationToken cancellationToken)
    {
        var channel = Channel.CreateBounded<WorksPage>(new BoundedChannelOptions(100)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait
        });
        var printer = Task.Run(async () =>
        {
            await foreach (var page in channel.Reader.ReadAllAsync(cancellationToken))
            {
                await Handler.HandleAsync(page, cancellationToken);
            }
        }, cancellationToken);
        await Parallel.ForAsync(1, pages + 1, cancellationToken,
            async (page, _) =>
            {
                var worksPage = await DownloadPageAsync(page, cancellationToken);
                await channel.Writer.WriteAsync(worksPage, cancellationToken);
            }
        );
        channel.Writer.Complete();
        await printer;
    }
}