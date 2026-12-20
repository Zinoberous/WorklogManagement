using System.Text.Json.Serialization;
using WorklogManagement.Domain.Core;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Domain.Worklogs;

public class Worklog : Entity
{
    [JsonIgnore]
    public int TicketId { get; private set; }
    public required RefTicket Ticket
    {
        get;
        set
        {
            field = value;
            TicketId = value.Id;
        }
    }

    public required DateOnly Date { get; set; }

    [JsonIgnore]
    public int TimeSpentSeconds { get; private set; }
    public required TimeSpan TimeSpent
    {
        get => TimeSpan.FromSeconds(TimeSpentSeconds);
        set => TimeSpentSeconds = (int)value.TotalSeconds;
    }

    public string? Description { get; set; }

    public ICollection<WorklogAttachment> Attachments { get; init; } = [];
}
