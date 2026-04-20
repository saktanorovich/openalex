using OpenAlex.Model;

namespace OpenAlex.Services;

public class WorksHandler : IWorksHandler
{
    public async Task HandleAsync(WorksPage worksPage, CancellationToken cancellationToken)
    {
        var works = worksPage.Works;
        if (works is not null)
        {
            await Console.Out.WriteLineAsync($"Page #{worksPage.PageNo}: {worksPage.ElapsedTime.TotalMilliseconds} ms");
            for (var i = 0; i < works.Count; ++i)
            {
                await PrintWork(works[i]);
            }
        }
        else
        {
            await Console.Out.WriteLineAsync($"Page #{worksPage.PageNo}: No works found.");
        }
    }

    private async Task PrintWork(Work work)
    {
        var title = Format(work.Title);
        await Console.Out.WriteLineAsync($"{title} {work.Id}");
    }

    private static string Format(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "[Untitled]".PadRight(80, ' ');
        if (title.Length > 80)
            return title[..(80 - 3)] + "...";
        else
            return title.PadRight(80, ' ');
    }
}
