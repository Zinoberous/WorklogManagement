using OneOf;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.UI.Components.Pages.TicketBoard;

public record TicketGroup
{
    public required OneOf<Ticket, RefTicket> Parent { get; init; }

    public IEnumerable<TicketGroup> Childs { get; init; } = [];
}
