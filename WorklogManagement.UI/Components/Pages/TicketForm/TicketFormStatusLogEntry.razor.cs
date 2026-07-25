using Microsoft.AspNetCore.Components;
using WorklogManagement.Shared.Models;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public partial class TicketFormStatusLogEntry
{
    [Parameter]
    public required TicketStatusLog StatusLog { get; set; }

    [Parameter]
    public EventCallback<TicketStatusLog> OnEdit { get; set; }

    [Inject]
    private TimeProvider TimeProvider { get; set; } = null!;

    private DateTime StartedAtLocal => StatusLog.StartedAt.Kind switch
    {
        DateTimeKind.Local => StatusLog.StartedAt,
        DateTimeKind.Utc => TimeZoneInfo.ConvertTimeFromUtc(StatusLog.StartedAt, TimeProvider.LocalTimeZone),
        _ => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(StatusLog.StartedAt, DateTimeKind.Utc), TimeProvider.LocalTimeZone),
    };

    private string Note
    {
        get => StatusLog.Note ?? string.Empty;
        set => _ = UpdateStatusLogAsync(StatusLog with { Note = value });
    }

    private bool ShowNote { get; set; }

    private void ToggleNote() => ShowNote = !ShowNote;

    private async Task UpdateStatusLogAsync(TicketStatusLog statusLog)
    {
        StatusLog = statusLog;
        await OnEdit.InvokeAsync(statusLog);
    }
}
