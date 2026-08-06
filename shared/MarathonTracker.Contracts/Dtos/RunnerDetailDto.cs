using MarathonTracker.Contracts.Enums;

namespace MarathonTracker.Contracts.Dtos;

public class RunnerDetailDto
{
    public Guid Id { get; set; }
    public string BibNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public RunnerStatus Status { get; set; } = RunnerStatus.Registered;
    public string Pace { get; set; } = "0:00";
    public string LastCheckpoint { get; set; } = "Start";
    public string EstimatedFinish { get; set; } = "--:--";
}
