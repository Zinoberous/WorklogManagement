using WorklogManagement.Data.Tickets;

namespace WorklogManagement.UI.Tickets;

public record Ticket
{
    public int Id { get; init; }

    public RefTicket? Ref { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Todo;

    public DateTime StatusStartedAt { get; init; } = DateTime.UtcNow;

    public string? StatusNote { get; set; }

    public DateTime? CreatedAt { get; init; }

    public IEnumerable<TicketAttachment> Attachments { get; init; } = [];

    public TimeSpan TimeSpent { get; init; } = TimeSpan.Zero;
}
