namespace OpenAlex.Services;

public class WorksDownloaderOptions
{
    public const string SectionName = "WorksDownloaderOptions";

    public WorksDownloaderType DownloaderType { get; set; }
    public int NumberOfPages { get; set; }
}