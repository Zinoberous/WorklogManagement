using System.Text.Json.Serialization;
using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.WorkTimes;

public class WorkTime : Entity
{
    [JsonIgnore]
    public int WorkTimeTypeId { get; private set; }
    public required WorkTimeType Type
    {
        get => (WorkTimeType)WorkTimeTypeId;
        set => WorkTimeTypeId = (int)value;
    }

    public required DateOnly Date { get; set; }

    [JsonIgnore]
    public int ExpectedSeconds { get; private set; }
    public required TimeSpan Expected
    {
        get => TimeSpan.FromSeconds(ExpectedSeconds);
        set => ExpectedSeconds = (int)value.TotalSeconds;
    }

    [JsonIgnore]
    public int ActualSeconds { get; private set; }
    public required TimeSpan Actual
    {
        get => TimeSpan.FromSeconds(ActualSeconds);
        set => ActualSeconds = (int)value.TotalSeconds;
    }

    public string? Note { get; set; }
}
