using Shared;

namespace StatsService.Models;

public class DailyPostActivated
{
    public required string Id { get; set; }
    public required DateOnly Date { get; set; }
    public required PostCategory Category { get; set; }
    public int ActivatedCount { get; set; }
}
