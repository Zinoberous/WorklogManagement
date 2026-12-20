using System.Text.Json.Serialization;
using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Tickets;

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
