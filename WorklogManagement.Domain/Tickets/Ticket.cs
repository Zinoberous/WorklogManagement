using System.Text.Json.Serialization;
using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Tickets;

public class Ticket : Entity
{
    [JsonIgnore]
    public int? RefId { get; private set; }
    public RefTicket? Ref
    {
        get;
        set
        {
            field = value;
            RefId = value?.Id;
        }
    }

    public required string Title { get; set; }

    public string? Description { get; set; }

    [JsonIgnore]
    public int TicketStatusId { get; private set; }
    public required TicketStatus Status
    {
        get => (TicketStatus)TicketStatusId;
        set
        {
            var statusId = (int)value;
            if (TicketStatusId == statusId)
            {
                return;
            }

            // Statuswechsel
            if (TicketStatusId != 0)
            {
                StatusNote = null;
            }

            TicketStatusId = statusId;
        }
    }

    public string? StatusNote { get; set; }

    public DateTimeOffset? StatusStartedAt { get; set; }

    public DateTimeOffset? CreatedAt { get; private init; }

    public ICollection<TicketAttachment> Attachments { get; init; } = [];

    public TimeSpan TimeSpent { get; set; }
}
