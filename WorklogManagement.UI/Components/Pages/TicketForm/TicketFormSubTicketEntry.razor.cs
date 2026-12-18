using Microsoft.AspNetCore.Components;
using WorklogManagement.Shared;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public partial class TicketFormSubTicketEntry
{
    [Parameter]
    public required Ticket Ticket { get; set; }
}
