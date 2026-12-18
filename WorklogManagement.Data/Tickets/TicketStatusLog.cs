using System.Text.Json.Serialization;
using WorklogManagement.Data.Core;

namespace WorklogManagement.Data.Tickets;

public class TicketStatusLog : Entity
{
    public required int TicketId { get; init; }

    [JsonIgnore]
    public int TicketStatusId { get; private set; }
    public required TicketStatus Status
    {
        get => (TicketStatus)TicketStatusId;
        init => TicketStatusId = (int)value;
    }

    public DateTimeOffset? StartedAt { get; private init; }

    public string? Note { get; set; }
}
