using ApiAggregator.Models;

namespace ApiAggregator.Services;

public interface IExternalApiClient
{
    string Name { get; }
    Task<IEnumerable<AggregatedItem>> FetchAsync(string query, CancellationToken ct);
}
