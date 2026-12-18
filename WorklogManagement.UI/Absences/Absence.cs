using WorklogManagement.Data.Absences;

namespace WorklogManagement.UI.Absences;

public record Absence
{
    public int Id { get; init; }

    public required AbsenceType Type { get; set; }

    public required DateOnly Date { get; init; }

    public required TimeSpan Duration { get; set; }

    public string? Note { get; set; }
}
