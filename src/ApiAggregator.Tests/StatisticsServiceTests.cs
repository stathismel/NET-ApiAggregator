using ApiAggregator.Services;
using Xunit;

public class StatisticsServiceTests
{
    [Fact]
    public void RecordAndSnapshotWorks()
    {
        var s = new StatisticsService();
        s.Record("X", TimeSpan.FromMilliseconds(50));
        s.Record("X", TimeSpan.FromMilliseconds(150));
        var snap = s.SnapshotByBucket();
        Assert.True(snap.ContainsKey("X"));
        Assert.Equal(2, snap["X"].TotalRequests);
    }
}