namespace WorklogManagement.Domain.Worklogs;

public sealed record WorklogUpsertRequest
{
    public int Id { get; init; }
    public required int TicketId { get; init; }
    public required DateOnly Date { get; init; }
    public required TimeSpan TimeSpent { get; init; }
    public string? Description { get; init; }
    public IEnumerable<WorklogAttachment> Attachments { get; init; } = [];
}
