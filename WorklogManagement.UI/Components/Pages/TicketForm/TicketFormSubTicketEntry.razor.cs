using Microsoft.AspNetCore.Components;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public partial class TicketFormSubTicketEntry
{
    [Parameter]
    public required Ticket Ticket { get; set; }
}
