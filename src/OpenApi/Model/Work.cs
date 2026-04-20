using System.Text.Json.Serialization;

namespace OpenAlex.Model;

public class Work
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }
}