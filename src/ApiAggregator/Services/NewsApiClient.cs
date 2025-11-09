using ApiAggregator.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiAggregator.Services;

public class NewsApiClient : IExternalApiClient
{
    private readonly HttpClient _client;
    private readonly string _apiKey;
    public string Name => "NewsApi";

    public NewsApiClient(HttpClient client, IOptions<ExternalApiOptions> opts)
    {
        _client = client;
        _apiKey = opts.Value.NewsApi.ApiKey ?? string.Empty;
    }

    public async Task<IEnumerable<AggregatedItem>> FetchAsync(string query, CancellationToken ct)
    {
        try
        {
            // Παίρνουμε raw JSON ως string
            var raw = await _client.GetStringAsync($"/everything?q={Uri.EscapeDataString(query)}&apiKey={_apiKey}", ct);

            // Parse σε JsonDocument
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;

            if (!root.TryGetProperty("articles", out var articles) || articles.ValueKind != JsonValueKind.Array)
                return Enumerable.Empty<AggregatedItem>();

            var list = new List<AggregatedItem>();

            foreach (var a in articles.EnumerateArray().Take(5)) // πρώτα 5 άρθρα
            {
                list.Add(new AggregatedItem
                {
                    Source = "NewsAPI",
                    Title = a.GetProperty("title").GetString() ?? string.Empty,
                    Description = a.GetProperty("description").GetString()
                });
            }

            return list;
        }
        catch (Exception ex)
        {
            // fallback σε κενό array αν υπάρχει σφάλμα
            return Enumerable.Empty<AggregatedItem>();
        }
    }

}
