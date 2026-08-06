using MarathonTracker.API.Services;
using MarathonTracker.Contracts.Dtos;
using Microsoft.AspNetCore.SignalR;

namespace MarathonTracker.API.Hubs;

public class TrackingHub : Hub
{
    private readonly RedisService _redisService;

    public TrackingHub(RedisService redisService)
    {
        _redisService = redisService;
    }

    public async Task<object> SendLocationUpdate(LocationUpdateDto location)
    {
        if (string.IsNullOrEmpty(location.RunnerId))
        {
            return new { status = "error", message = "RunnerId requerido" };
        }

        // Validación de Geofence para descartar coordenadas fuera de rango
        if (!ValidateGeofence(location.Latitude, location.Longitude))
        {
            return new { status = "rejected", message = "Coordenadas fuera del geofence de la carrera" };
        }

        // 1. Guardar en Redis GeoSpatial
        await _redisService.AddLivePositionAsync(location.RunnerId, location.Longitude, location.Latitude);

        // 2. Actualizar Leaderboard en Redis
        var category = string.IsNullOrEmpty(location.Category) ? "General" : location.Category;
        await _redisService.UpdateLeaderboardAsync(category, location.Timestamp, location.RunnerId);

        // 3. Emitir actualización a todos los clientes suscritos al mapa/tablero
        await Clients.All.SendAsync("LivePositionBroadcast", location);

        return new { status = "ok", runnerId = location.RunnerId, lat = location.Latitude, lon = location.Longitude };
    }

    private bool ValidateGeofence(double lat, double lon)
    {
        return lat is >= -90 and <= 90 && lon is >= -180 and <= 180;
    }
}
