namespace OpenAlex.Services;

public interface IWorksDownloader
{
    Task DownloadWorksAsync(int pages, CancellationToken cancellationToken);
}