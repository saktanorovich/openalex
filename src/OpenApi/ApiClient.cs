using System.Net.Http.Headers;
using System.Text.Json;
using System.Web;
using OpenAlex.Model;

namespace OpenAlex;

public class ApiClient : IApiClient
{
    private readonly Uri baseAddress = new("https://api.openalex.org");
    private HttpClient? httpClient;

    public ApiClient()
    {
        httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("OpenAlexApi", "0.0.1"));
    }

    public async Task<Response<Work>?> FindWorksAsync(int page, int perPage, CancellationToken cancellationToken)
    {
        var builder = new UriBuilder(new Uri(baseAddress, "/works"));
        var query = HttpUtility.ParseQueryString("");
        query["page"] = page.ToString();
        query["per-page"] = perPage.ToString();
        query["select"] = "id,title";
        builder.Query = query.ToString();
        var url = builder.ToString();
        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
        var responseMessage = await httpClient!.SendAsync(requestMessage, cancellationToken);
        responseMessage.EnsureSuccessStatusCode();
        var responseStream = await responseMessage.Content.ReadAsStreamAsync(cancellationToken);
        var response = JsonSerializer.Deserialize<Response<Work>>(responseStream);
        return response;
    }

    public void Dispose()
    {
        httpClient?.Dispose();
        httpClient = null;
    }

    public async ValueTask DisposeAsync()
    {
        if (httpClient is IAsyncDisposable httpClientAsyncDisposable)
            await httpClientAsyncDisposable.DisposeAsync();
        else if (httpClient != null)
            httpClient.Dispose();
        httpClient = null;
    }
}
