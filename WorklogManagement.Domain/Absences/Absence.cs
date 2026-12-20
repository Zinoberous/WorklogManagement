using System.Text.Json.Serialization;
using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Absences;

public class Absence : Entity
{
    [JsonIgnore]
    public int AbsenceTypeId { get; private set; }
    public required AbsenceType Type
    {
        get => (AbsenceType)AbsenceTypeId;
        set => AbsenceTypeId = (int)value;
    }

    public required DateOnly Date { get; set; }

    [JsonIgnore]
    public int DurationSeconds { get; private set; }
    public required TimeSpan Duration
    {
        get => TimeSpan.FromSeconds(DurationSeconds);
        set => DurationSeconds = (int)value.TotalSeconds;
    }

    public string? Note { get; set; }
}
