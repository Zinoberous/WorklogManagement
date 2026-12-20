using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.UI.Tickets;

internal static class TicketPresentation
{
    private const string Black = "black";

    internal static readonly Dictionary<TicketStatus, string> TicketStatusLabels = new()
    {
        { TicketStatus.Todo, "Zu erledigen" },
        { TicketStatus.Running, "In Bearbeitung" },
        { TicketStatus.Paused, "Pausiert" },
        { TicketStatus.Blocked, "Blockiert" },
        { TicketStatus.Done, "Erledigt" },
        { TicketStatus.Canceled, "Abgebrochen" },
        { TicketStatus.Continuous, "Dauerauftrag" },
        { TicketStatus.WithColleague, "Beim Kollegen" },
    };

    internal static readonly Dictionary<TicketStatus, string> TicketStatusColor = new()
    {
        { TicketStatus.Todo, Black },
        { TicketStatus.Running, Black },
        { TicketStatus.Paused, Black },
        { TicketStatus.Blocked, Black },
        { TicketStatus.Done, Black },
        { TicketStatus.Canceled, "white" },
        { TicketStatus.Continuous, Black },
        { TicketStatus.WithColleague, Black },
    };

    internal static readonly Dictionary<TicketStatus, string> TicketStatusBgColor = new()
    {
        { TicketStatus.Todo, "gray" },
        { TicketStatus.Running, "yellow" },
        { TicketStatus.Paused, "orange" },
        { TicketStatus.Blocked, "lightcoral" },
        { TicketStatus.Done, "lightgreen" },
        { TicketStatus.Canceled, "darkred" },
        { TicketStatus.Continuous, "plum" },
        { TicketStatus.WithColleague, "lightblue" },
    };

    internal static readonly IEnumerable<TicketStatus> TicketStatusDone = [
        TicketStatus.Done,
        TicketStatus.Canceled,
    ];
}
