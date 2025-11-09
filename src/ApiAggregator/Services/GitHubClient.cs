using ApiAggregator.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiAggregator.Services;

public class GitHubClient : IExternalApiClient
{
    private readonly HttpClient _client;
    public string Name => "GitHub";

    public GitHubClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<IEnumerable<AggregatedItem>> FetchAsync(string query, CancellationToken ct)
    {
        var resp = await _client.GetFromJsonAsync<JsonElement>(
            $"/search/repositories?q={Uri.EscapeDataString(query)}&per_page=5", ct);

        if (resp.ValueKind == JsonValueKind.Undefined) return Array.Empty<AggregatedItem>();

        var items = new List<AggregatedItem>();
        if (resp.TryGetProperty("items", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var r in arr.EnumerateArray())
            {
                items.Add(new AggregatedItem
                {
                    Source = Name,
                    Title = r.GetProperty("full_name").GetString() ?? string.Empty,
                    Description = r.GetProperty("description").GetString(),
                    Url = r.GetProperty("html_url").GetString(),
                    PublishedAt = r.GetProperty("created_at").GetDateTimeOffset()
                });
            }
        }
        return items;
    }
}
