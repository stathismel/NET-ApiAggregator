using ApiAggregator.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace ApiAggregator.Services;

public class AggregationService
{
    private readonly IEnumerable<IExternalApiClient> _clients;
    private readonly IMemoryCache _cache;
    private readonly StatisticsService _stats;
    private readonly CacheOptions _cacheOptions;

    public AggregationService(
        IEnumerable<IExternalApiClient> clients,
        IMemoryCache cache,
        StatisticsService stats,
        IOptions<CacheOptions> cacheOpts)
    {
        _clients = clients;
        _cache = cache;
        _stats = stats;
        _cacheOptions = cacheOpts.Value;
    }

    public async Task<IEnumerable<AggregatedItem>> AggregateAsync(string q, string? sortBy, CancellationToken ct)
    {
        string cacheKey = $"agg::{q}::{sortBy}";
        if (_cache.TryGetValue(cacheKey, out IEnumerable<AggregatedItem> cached))
            return cached;

        var tasks = _clients.Select(async c =>
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var items = await c.FetchAsync(q, ct);
                sw.Stop();
                _stats.Record(c.Name, sw.Elapsed);
                return items;
            }
            catch (Exception ex)
            {
                sw.Stop();
                _stats.Record(c.Name, sw.Elapsed, failed: true);
                return new List<AggregatedItem>
                {
                    new AggregatedItem
                    {
                        Source = c.Name,
                        Title = "(fallback) Service unavailable",
                        Description = ex.Message
                    }
                };
            }
        });

        var results = await Task.WhenAll(tasks);
        var merged = results.SelectMany(x => x).ToList();

        if (!string.IsNullOrEmpty(sortBy))
        {
            if (sortBy.Equals("date", StringComparison.OrdinalIgnoreCase))
                merged = merged.OrderByDescending(x => x.PublishedAt ?? DateTimeOffset.MinValue).ToList();
            else if (sortBy.Equals("source", StringComparison.OrdinalIgnoreCase))
                merged = merged.OrderBy(x => x.Source).ToList();
        }

        _cache.Set(cacheKey, merged, TimeSpan.FromSeconds(_cacheOptions.DefaultTtlSeconds));
        return merged;
    }
}
