using System.Diagnostics;
using MarathonTracker.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MarathonTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaderboardController : ControllerBase
{
    private readonly RedisService _redisService;

    public LeaderboardController(RedisService redisService)
    {
        _redisService = redisService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTop10([FromQuery] string category = "General")
    {
        var stopwatch = Stopwatch.StartNew();

        // Consulta directa a Redis Sorted Sets (< 50ms)
        var topRunners = await _redisService.GetTopLeaderboardAsync(category, 10);

        stopwatch.Stop();

        return Ok(new
        {
            category,
            latencyMs = stopwatch.ElapsedMilliseconds,
            count = topRunners.Count,
            data = topRunners
        });
    }
}
