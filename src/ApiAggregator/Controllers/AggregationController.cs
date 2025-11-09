using ApiAggregator.Models;
using ApiAggregator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiAggregator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AggregationController : ControllerBase
{
    private readonly AggregationService _agg;
    private readonly StatisticsService _stats;

    public AggregationController(AggregationService agg, StatisticsService stats)
    {
        _agg = agg;
        _stats = stats;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] string? sort)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("q is required");

        var items = await _agg.AggregateAsync(q, sort, HttpContext.RequestAborted);
        return Ok(items);
    }

    [HttpGet("stats")]
    public IActionResult Stats()
    {
        var snap = _stats.SnapshotByBucket();
        return Ok(snap.Values);
    }
}
