namespace MarathonTracker.Contracts.Dtos;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string RunnerId { get; set; } = string.Empty;
    public double Score { get; set; }
    public RunnerDetailDto? Detail { get; set; }
}
