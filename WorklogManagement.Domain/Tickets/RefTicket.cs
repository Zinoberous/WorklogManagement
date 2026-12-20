namespace WorklogManagement.Domain.Tickets;

public sealed class RefTicket
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required TicketStatus Status { get; init; }
}
