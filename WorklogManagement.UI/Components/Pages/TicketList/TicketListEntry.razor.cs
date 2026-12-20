using Microsoft.AspNetCore.Components;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.UI.Extensions;

namespace WorklogManagement.UI.Components.Pages.TicketList;

public partial class TicketListEntry
{
    [Parameter]
    public required Ticket Ticket { get; set; }

    [Parameter]
    public EventCallback<TicketUpsertRequest> OnEdit { get; set; }

    [Parameter]
    public EventCallback OnDelete { get; set; }

    private string Title
    {
        get => Ticket.Title;
        set => _ = UpdateTicketAsync(Ticket.ToUpsertRequest() with { Title = value });
    }

    private string Description
    {
        get => Ticket.Description ?? string.Empty;
        set => _ = UpdateTicketAsync(Ticket.ToUpsertRequest() with { Description = value });
    }

    private bool ShowDescription { get; set; }

    private void ToggleDescription() => ShowDescription = !ShowDescription;

    private IEnumerable<TicketAttachment> Attachments => Ticket.Attachments;

    private Task AttachmentsChanged(IEnumerable<TicketAttachment> attachments)
        => UpdateTicketAsync(Ticket.ToUpsertRequest() with { Attachments = [.. attachments] });

    private bool IsOpenAttachmentsDialog { get; set; }

    private void OpenAttachmentsDialog() => IsOpenAttachmentsDialog = true;

    private TicketStatus SelectedStatus
    {
        get => Ticket.Status;
        set
        {
            _ = UpdateTicketAsync(Ticket.ToUpsertRequest() with { Status = value, StatusNote = null });
        }
    }

    private string StatusNote
    {
        get => Ticket.StatusNote ?? string.Empty;
        set => _ = UpdateTicketAsync(Ticket.ToUpsertRequest() with { StatusNote = value });
    }

    private bool ShowStatusNote { get; set; }

    private void ToggleStatusNote() => ShowStatusNote = !ShowStatusNote;

    private Task UpdateTicketAsync(TicketUpsertRequest request)
        => OnEdit.InvokeAsync(request);
}
