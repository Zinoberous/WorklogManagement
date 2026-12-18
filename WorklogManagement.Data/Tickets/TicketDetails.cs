namespace WorklogManagement.Data.Tickets;

internal sealed class TicketDetails
{
    public int TicketId { get; init; }

    public TicketStatus Status { get; init; }

    public string? StatusNote { get; init; }

    public DateTimeOffset? StatusStartedAt { get; init; }

    public long TimeSpentSeconds { get; init; }
}
