using System.Text.Json.Serialization;
using WorklogManagement.Data.Core;

namespace WorklogManagement.Data.Tickets;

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

            TicketStatusId = statusId;

            if (Details is { } details && details.Status == value)
            {
                if (string.IsNullOrWhiteSpace(StatusNote))
                {
                    StatusNote = details.StatusNote;
                }

                StatusStartedAt = details.StatusStartedAt;
            }
            else
            {
                if (TicketStatusId != 0)
                {
                    StatusNote = null;
                }

                StatusStartedAt = null;
            }
        }
    }

    public string? StatusNote { get; set; }

    public DateTimeOffset? StatusStartedAt { get; private set; }

    public DateTimeOffset? CreatedAt { get; private init; }

    public ICollection<TicketAttachment> Attachments { get; init; } = [];

    public TimeSpan TimeSpent => TimeSpan.FromSeconds(Details?.TimeSpentSeconds ?? 0);

    internal TicketDetails? Details
    {
        get;
        set
        {
            field = value;

            if (value is not null)
            {
                StatusNote = value.StatusNote;
                StatusStartedAt = value.StatusStartedAt;
            }
        }
    }
}
