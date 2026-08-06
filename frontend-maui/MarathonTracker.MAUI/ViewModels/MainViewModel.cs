using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MarathonTracker.MAUI.Services;

namespace MarathonTracker.MAUI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly SignalRClientService _signalRService;
    private CancellationTokenSource? _gpsCancellationTokenSource;

    [ObservableProperty]
    private string _runnerId = "RUNNER-1042";

    [ObservableProperty]
    private string _category = "Elite Male";

    [ObservableProperty]
    private string _statusMessage = "Estado: Listo para conectar";

    [ObservableProperty]
    private bool _isTracking;

    [ObservableProperty]
    private double _currentLatitude;

    [ObservableProperty]
    private double _currentLongitude;

    public MainViewModel(SignalRClientService signalRService)
    {
        _signalRService = signalRService;
        _signalRService.OnStatusChanged += (status) => StatusMessage = status;
    }

    [RelayCommand]
    private async Task ToggleTrackingAsync()
    {
        if (IsTracking)
        {
            // Detener Tracking
            _gpsCancellationTokenSource?.Cancel();
            await _signalRService.DisconnectAsync();
            IsTracking = false;
            StatusMessage = "Tracking Detenido";
        }
        else
        {
            // Iniciar Tracking
            await _signalRService.ConnectAsync();
            if (_signalRService.IsConnected)
            {
                IsTracking = true;
                _gpsCancellationTokenSource = new CancellationTokenSource();
                _ = Task.Run(() => StartGpsLoopAsync(_gpsCancellationTokenSource.Token));
            }
        }
    }

    private async Task StartGpsLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(5));
                var location = await Geolocation.Default.GetLocationAsync(request, cancellationToken);

                if (location != null)
                {
                    CurrentLatitude = location.Latitude;
                    CurrentLongitude = location.Longitude;

                    await _signalRService.SendLocationUpdateAsync(RunnerId, Category, CurrentLatitude, CurrentLongitude);
                    StatusMessage = $"Transmitido GPS: {CurrentLatitude:F5}, {CurrentLongitude:F5}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"GPS Error: {ex.Message}";
            }

            await Task.Delay(3000, cancellationToken);
        }
    }
}
