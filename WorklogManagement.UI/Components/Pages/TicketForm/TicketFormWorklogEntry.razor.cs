using Microsoft.AspNetCore.Components;
using WorklogManagement.Domain.Worklogs;
using WorklogManagement.UI.Extensions;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public partial class TicketFormWorklogEntry
{
    [Parameter]
    public required Worklog Worklog { get; set; }

    [Parameter]
    public EventCallback<WorklogUpsertRequest> OnEdit { get; set; }

    [Parameter]
    public EventCallback OnDelete { get; set; }

    private DateOnly Date
    {
        get => Worklog.Date;
        set => _ = UpdateWorklogAsync(Worklog.ToUpsertRequest() with { Date = value });
    }

    private TimeSpan TimeSpent
    {
        get => Worklog.TimeSpent;
        set => _ = UpdateWorklogAsync(Worklog.ToUpsertRequest() with { TimeSpent = value });
    }

    private string Description
    {
        get => Worklog.Description ?? string.Empty;
        set => _ = UpdateWorklogAsync(Worklog.ToUpsertRequest() with { Description = value });
    }

    private bool ShowDescription { get; set; }

    private void ToggleDescription() => ShowDescription = !ShowDescription;

    private IEnumerable<WorklogAttachment> Attachments => Worklog.Attachments;

    private Task AttachmentsChanged(IEnumerable<WorklogAttachment> attachments)
        => UpdateWorklogAsync(Worklog.ToUpsertRequest() with { Attachments = [.. attachments] });

    private bool IsOpenAttachmentsDialog { get; set; }

    private void OpenAttachmentsDialog() => IsOpenAttachmentsDialog = true;

    private Task UpdateWorklogAsync(WorklogUpsertRequest request)
        => OnEdit.InvokeAsync(request);
}
