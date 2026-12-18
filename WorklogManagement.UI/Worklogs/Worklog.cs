﻿namespace WorklogManagement.UI.Worklogs;

public record Worklog
{
    public int Id { get; init; }

    public required DateOnly Date { get; init; }

    public required RefTicket Ticket { get; init; }

    public string? Description { get; init; }

    public required TimeSpan TimeSpent { get; init; }

    public IEnumerable<WorklogAttachment> Attachments { get; init; } = [];
}
