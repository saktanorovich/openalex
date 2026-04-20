using OpenAlex.Services;

namespace OpenAlex.Services;

public class WorksDownloaderFactory(IApiClient apiClient, IWorksHandler worksHandler)
{
    public IWorksDownloader Create(WorksDownloaderType worksDownloaderType)
    {
        switch (worksDownloaderType)
        {
            case WorksDownloaderType.Parallel: return new WorksDownloaderParallel(apiClient, worksHandler);
            case WorksDownloaderType.WhenEach: return new WorksDownloaderWhenEach(apiClient, worksHandler);
        }
        throw new ArgumentOutOfRangeException(nameof(worksDownloaderType));
    }
}