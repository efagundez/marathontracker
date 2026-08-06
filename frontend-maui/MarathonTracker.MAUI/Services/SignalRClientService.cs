using MarathonTracker.Contracts.Dtos;
using Microsoft.AspNetCore.SignalR.Client;

namespace MarathonTracker.MAUI.Services;

public class SignalRClientService
{
    private HubConnection? _hubConnection;
    public event Action<LocationUpdateDto>? OnLocationBroadcastReceived;
    public event Action<string>? OnStatusChanged;

    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

    public async Task ConnectAsync(string serverUrl = "http://10.0.2.2:5000/hubs/tracking") // 10.0.2.2 para Android Emulator
    {
        if (_hubConnection != null && IsConnected) return;

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(serverUrl)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<LocationUpdateDto>("LivePositionBroadcast", (location) =>
        {
            OnLocationBroadcastReceived?.Invoke(location);
        });

        _hubConnection.Closed += async (error) =>
        {
            OnStatusChanged?.Invoke("Desconectado");
            await Task.CompletedTask;
        };

        try
        {
            await _hubConnection.StartAsync();
            OnStatusChanged?.Invoke("Conectado a ASP.NET Core SignalR Hub");
        }
        catch (Exception ex)
        {
            OnStatusChanged?.Invoke($"Error de conexión: {ex.Message}");
        }
    }

    public async Task SendLocationUpdateAsync(string runnerId, string category, double lat, double lon)
    {
        if (_hubConnection == null || !IsConnected) return;

        var dto = new LocationUpdateDto
        {
            RunnerId = runnerId,
            Category = category,
            Latitude = lat,
            Longitude = lon,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        await _hubConnection.InvokeAsync("SendLocationUpdate", dto);
    }

    public async Task DisconnectAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
            OnStatusChanged?.Invoke("Desconectado");
        }
    }
}
