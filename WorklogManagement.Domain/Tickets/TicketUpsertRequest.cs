namespace WorklogManagement.Domain.Tickets;

public sealed record TicketUpsertRequest
{
    public int Id { get; init; }
    public int? RefId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public TicketStatus Status { get; init; } = TicketStatus.Todo;
    public string? StatusNote { get; init; }
    public IEnumerable<TicketAttachment> Attachments { get; init; } = [];
}
