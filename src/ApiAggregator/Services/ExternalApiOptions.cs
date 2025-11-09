namespace ApiAggregator.Services;
public class ExternalApiOptions
{
    public OpenWeatherOptions OpenWeather { get; set; } = new();
    public NewsApiOptions NewsApi { get; set; } = new();
}

public class OpenWeatherOptions { public string? ApiKey { get; set; } }
public class NewsApiOptions { public string? ApiKey { get; set; } }