using ApiAggregator.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiAggregator.Services;

public class OpenWeatherClient : IExternalApiClient
{
    private readonly HttpClient _client;
    private readonly string _apiKey;

    public OpenWeatherClient(HttpClient client, IConfiguration config)
    {
        _client = client;
        _apiKey = config["ExternalApis:OpenWeather:ApiKey"] ?? "";
    }

    public string Name => "OpenWeather";

    public async Task<IEnumerable<AggregatedItem>> FetchAsync(string query, CancellationToken ct)
    {
        // Συντεταγμένες για γνωστές πόλεις
        var coordinates = new Dictionary<string, (double lat, double lon)>
        {
            ["athens"] = (37.9838, 23.7275),
            ["thessaloniki"] = (40.6401, 22.9444),
            ["patras"] = (38.2466, 21.7346),
        };

        if (!coordinates.TryGetValue(query.ToLower(), out var coords))
            return Array.Empty<AggregatedItem>();

        var url = $"https://api.openweathermap.org/data/3.0/onecall?lat={coords.lat}&lon={coords.lon}&appid={_apiKey}&units=metric";

        try
        {
            var response = await _client.GetFromJsonAsync<JsonElement>(url, ct);
            var current = response.GetProperty("current");

            var temp = current.GetProperty("temp").GetDouble();
            var weather = current.GetProperty("weather")[0].GetProperty("description").GetString();

            return new[]
            {
                new AggregatedItem
                {
                    Source = Name,
                    Title = $"Weather in {query}",
                    Description = $"{weather}, {temp}°C"
                }
            };
        }
        catch
        {
            return Array.Empty<AggregatedItem>();
        }
    }
}
