using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.UI.Extensions;

internal static class UpsertRequestExtensions
{
    internal static TicketUpsertRequest ToUpsertRequest(this Ticket ticket) => new()
    {
        Id = ticket.Id,
        RefId = ticket.Ref?.Id,
        Title = ticket.Title,
        Description = ticket.Description,
        Status = ticket.Status,
        StatusNote = ticket.StatusNote,
        Attachments = ticket.Attachments,
    };

    internal static WorklogUpsertRequest ToUpsertRequest(this Worklog worklog) => new()
    {
        Id = worklog.Id,
        TicketId = worklog.Ticket.Id,
        Date = worklog.Date,
        TimeSpent = worklog.TimeSpent,
        Description = worklog.Description,
        Attachments = worklog.Attachments,
    };
}
