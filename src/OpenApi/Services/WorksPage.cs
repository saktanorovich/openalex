using OpenAlex.Model;

namespace OpenAlex.Services;

public record WorksPage(int pageNo, List<Work>? works, TimeSpan elapsedTime)
{
    public readonly int PageNo = pageNo;
    public readonly List<Work>? Works = works;
    public readonly TimeSpan ElapsedTime = elapsedTime;
}