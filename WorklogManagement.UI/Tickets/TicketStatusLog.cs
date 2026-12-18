using WorklogManagement.Data.Tickets;

namespace WorklogManagement.UI.Tickets;

public record TicketStatusLog
{
    public int Id { get; init; }

    public required int TicketId { get; init; }

    public required TicketStatus Status { get; init; }

    public required DateTime StartedAt { get; init; }

    public string? Note { get; init; }
}
