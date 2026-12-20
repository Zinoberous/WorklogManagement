using Microsoft.AspNetCore.Components;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public partial class TicketFormStatusLogEntry
{
    [Parameter]
    public required TicketStatusLog StatusLog { get; set; }

    [Parameter]
    public EventCallback<TicketStatusLog> OnEdit { get; set; }

    [Inject]
    private TimeProvider TimeProvider { get; set; } = null!;

    private DateTimeOffset? StartedAtLocal => StatusLog.StartedAt is { } startedAt
        ? TimeZoneInfo.ConvertTime(startedAt, TimeProvider.LocalTimeZone)
        : null;

    private string Note
    {
        get => StatusLog.Note ?? string.Empty;
        set => _ = OnEdit.InvokeAsync(new TicketStatusLog
        {
            Id = StatusLog.Id,
            TicketId = StatusLog.TicketId,
            Status = StatusLog.Status,
            Note = value,
        });
    }

    private bool ShowNote { get; set; }

    private void ToggleNote() => ShowNote = !ShowNote;
}
