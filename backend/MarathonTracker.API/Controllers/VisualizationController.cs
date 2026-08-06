using MarathonTracker.API.Services;
using MarathonTracker.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MarathonTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisualizationController : ControllerBase
{
    private readonly RedisService _redisService;

    public VisualizationController(RedisService redisService)
    {
        _redisService = redisService;
    }

    [HttpGet("geojson")]
    public async Task<IActionResult> GetLiveGeoJson()
    {
        var positions = await _redisService.GetAllLivePositionsAsync();

        var geoJson = new GeoJsonFeatureCollection
        {
            Features = positions.Select(p => new GeoJsonFeature
            {
                Geometry = new GeoJsonGeometry
                {
                    Coordinates = new[] { p.Longitude, p.Latitude }
                },
                Properties = new Dictionary<string, object>
                {
                    { "runnerId", p.RunnerId }
                }
            }).ToList()
        };

        return Ok(geoJson);
    }
}
