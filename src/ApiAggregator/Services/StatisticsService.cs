using System.Collections.Concurrent;

namespace ApiAggregator.Services;

public class StatisticsService
{
    private readonly ConcurrentDictionary<string, List<TimeSpan>> _records = new();
    private readonly ConcurrentDictionary<string, long> _totalRequests = new();

    public void Record(string apiName, TimeSpan elapsed, bool failed = false)
    {
        _records.AddOrUpdate(apiName,
            _ => new List<TimeSpan> { elapsed },
            (_, list) => { lock (list) { list.Add(elapsed); } return list; });

        _totalRequests.AddOrUpdate(apiName, 1, (_, old) => old + 1);
    }

    public IReadOnlyDictionary<string, ApiStatsSnapshot> SnapshotByBucket()
    {
        var result = new Dictionary<string, ApiStatsSnapshot>();
        foreach (var kv in _records)
        {
            List<TimeSpan> list;
            lock (kv.Value) { list = kv.Value.ToList(); }

            var avg = list.Any()
                ? TimeSpan.FromMilliseconds(list.Average(t => t.TotalMilliseconds))
                : TimeSpan.Zero;

            var buckets = new Dictionary<string, int>
            {
                ["fast"] = list.Count(t => t.TotalMilliseconds < 100),
                ["average"] = list.Count(t => t.TotalMilliseconds is >= 100 and <= 200),
                ["slow"] = list.Count(t => t.TotalMilliseconds > 200)
            };

            result[kv.Key] = new ApiStatsSnapshot
            {
                ApiName = kv.Key,
                TotalRequests = _totalRequests.GetValueOrDefault(kv.Key),
                AverageResponseMs = avg.TotalMilliseconds,
                Buckets = buckets
            };
        }
        return result;
    }
}

public record ApiStatsSnapshot
{
    public string ApiName { get; init; } = default!;
    public long TotalRequests { get; init; }
    public double AverageResponseMs { get; init; }
    public Dictionary<string, int> Buckets { get; init; } = new();
}
