namespace MarathonTracker.Contracts.Dtos;

public class LocationUpdateDto
{
    public string RunnerId { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
