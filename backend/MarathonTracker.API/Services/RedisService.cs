using System.Text.Json;
using MarathonTracker.Contracts.Dtos;
using StackExchange.Redis;

namespace MarathonTracker.API.Services;

public class RedisService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public RedisService(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = _redis.GetDatabase();
    }

    /// <summary>
    /// 1. Live Location (GeoSpatial)
    /// Command: GEOADD race:live_positions <lon> <lat> <runner_id>
    /// </summary>
    public async Task<bool> AddLivePositionAsync(string runnerId, double longitude, double latitude)
    {
        return await _db.GeoAddAsync("race:live_positions", longitude, latitude, runnerId);
    }

    public async Task<List<(string RunnerId, double Longitude, double Latitude)>> GetAllLivePositionsAsync()
    {
        var members = await _db.SortedSetRangeByRankAsync("race:live_positions", 0, -1);
        var positions = new List<(string, double, double)>();

        foreach (var member in members)
        {
            var runnerId = member.ToString();
            var pos = await _db.GeoPositionAsync("race:live_positions", runnerId);
            if (pos.HasValue)
            {
                positions.Add((runnerId, pos.Value.Longitude, pos.Value.Latitude));
            }
        }

        return positions;
    }

    /// <summary>
    /// 2. Live Ranking (Sorted Sets)
    /// Command: ZADD race:leaderboard:<category> <timestamp_score> <runner_id>
    /// </summary>
    public async Task<bool> UpdateLeaderboardAsync(string category, double score, string runnerId)
    {
        var key = $"race:leaderboard:{category}";
        return await _db.SortedSetAddAsync(key, runnerId, score);
    }

    public async Task<List<LeaderboardEntryDto>> GetTopLeaderboardAsync(string category, int limit = 10)
    {
        var key = $"race:leaderboard:{category}";
        // Menor score (tiempo) es mejor posición
        var entries = await _db.SortedSetRangeByRankWithScoresAsync(key, 0, limit - 1, Order.Ascending);

        var result = new List<LeaderboardEntryDto>();
        int rank = 1;

        foreach (var entry in entries)
        {
            var runnerId = entry.Element.ToString();
            var score = entry.Score;
            var detail = await GetRunnerDetailAsync(runnerId);

            result.Add(new LeaderboardEntryDto
            {
                Rank = rank++,
                RunnerId = runnerId,
                Score = score,
                Detail = detail
            });
        }

        return result;
    }

    /// <summary>
    /// 3. Runner Payload (JSON Cache)
    /// Key: runner:detail:<id>
    /// </summary>
    public async Task SetRunnerDetailAsync(string runnerId, RunnerDetailDto detail)
    {
        var key = $"runner:detail:{runnerId}";
        var json = JsonSerializer.Serialize(detail);
        await _db.StringSetAsync(key, json);
    }

    public async Task<RunnerDetailDto?> GetRunnerDetailAsync(string runnerId)
    {
        var key = $"runner:detail:{runnerId}";
        var json = await _db.StringGetAsync(key);
        if (json.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<RunnerDetailDto>(json!);
    }
}
