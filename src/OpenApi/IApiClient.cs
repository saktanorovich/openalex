using OpenAlex.Model;

namespace OpenAlex;

public interface IApiClient : IDisposable, IAsyncDisposable
{
    Task<Response<Work>?> FindWorksAsync(int page, int perPage, CancellationToken cancellationToken);
}