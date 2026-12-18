using WorklogManagement.Data.WorkTimes;

namespace WorklogManagement.UI.WorkTimes;

public record WorkTime
{
    public int Id { get; init; }

    public required WorkTimeType Type { get; set; }

    public required DateOnly Date { get; init; }

    public required TimeSpan Expected { get; set; }

    public required TimeSpan Actual { get; set; }

    public string? Note { get; set; }
}
