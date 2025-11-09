namespace ApiAggregator.Models;

public class AggregatedItem
{
    public string Source { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public string? Url { get; set; }
}
