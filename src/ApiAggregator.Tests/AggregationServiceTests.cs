using ApiAggregator.Models;
using ApiAggregator.Services;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

public class AggregationServiceTests
{
    [Fact]
    public async Task AggregateCombinesFromAllClients()
    {
        var clients = new List<IExternalApiClient> {
            new FakeClient("A", new[]{ new AggregatedItem{ Source="A", Title="a1" }}),
            new FakeClient("B", new[]{ new AggregatedItem{ Source="B", Title="b1" }})
        };
        var mem = new MemoryCache(new MemoryCacheOptions());
        var stats = new StatisticsService();
        var svc = new AggregationService(clients, mem, stats, Options.Create(new CacheOptions{ DefaultTtlSeconds = 10 }));

        var res = await svc.AggregateAsync("q", null, CancellationToken.None);
        Assert.Contains(res, r => r.Source == "A");
        Assert.Contains(res, r => r.Source == "B");
    }

    class FakeClient : IExternalApiClient
    {
        public string Name { get; }
        private IEnumerable<AggregatedItem> _items;
        public FakeClient(string name, IEnumerable<AggregatedItem> items) { Name = name; _items = items; }
        public Task<IEnumerable<AggregatedItem>> FetchAsync(string query, CancellationToken ct) => Task.FromResult(_items);
    }
}