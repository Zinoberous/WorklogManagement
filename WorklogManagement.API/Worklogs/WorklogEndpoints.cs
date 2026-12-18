using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data;
using WorklogManagement.Data.Tickets;
using WorklogManagement.Data.Worklogs;
using WorklogManagement.Shared;

namespace WorklogManagement.API.Worklogs;

internal static partial class WorklogEndpoints
{
    private static readonly Dictionary<string, string> _aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(Worklog.TimeSpent)] = nameof(Worklog.TimeSpentSeconds),
    };

    internal static IEndpointRouteBuilder RegisterWorklogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/worklogs").WithTags("Worklogs");

        group.MapGet("", GetWorklogsAsync);
        group.MapGet("/{id}", GetWorklogAsync);
        group.MapPost("", SaveWorklogAsync);
        group.MapDelete("/{id}", DeleteWorklogAsync);

        RegisterAttachmentEndpoints(group.MapGroup("/worklogAttachments"));

        return app;
    }

    private static async Task<Page<Worklog>> GetWorklogsAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        var page = await PageQuery.ReadAsync(
            context.Worklogs.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _aliases,
            cancellationToken);

        await LoadAttachmentsAsync(page.Items.SelectMany(worklog => worklog.Attachments), cancellationToken);

        return page;
    }

    private static async Task<Worklog> GetWorklogAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        var worklog = await context.Worklogs
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        await LoadAttachmentsAsync(worklog.Attachments, cancellationToken);

        return worklog;
    }

    private static Task<Worklog> SaveWorklogAsync(WorklogManagementDbContext context, Worklog item, CancellationToken cancellationToken)
    {
        return SaveAttachmentChangesAsync(
            context,
            async files =>
            {
                var ticket = await context
                    .Set<RefTicket>()
                    .SingleAsync(x => x.Id == item.TicketId, cancellationToken);

                var worklog = await context.Worklogs
                    .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

                if (worklog is null)
                {
                    worklog = new Worklog { Ticket = ticket, Date = item.Date, TimeSpent = item.TimeSpent };
                    context.Worklogs.Add(worklog);
                }

                worklog.Ticket = ticket;
                worklog.Date = item.Date;
                worklog.TimeSpent = item.TimeSpent;
                worklog.Description = item.Description;

                await context.SaveChangesAsync(cancellationToken);

                await files.SynchronizeAsync(
                    context.WorklogAttachments,
                    worklog.Attachments,
                    item.Attachments,
                    worklog.Id,
                    cancellationToken);

                return worklog;
            },
            cancellationToken);
    }

    private static async Task DeleteWorklogAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        await SaveAttachmentChangesAsync(
            context,
            async files =>
            {
                var worklog = await context.Worklogs
                    .SingleAsync(x => x.Id == id, cancellationToken);

                foreach (var attachment in worklog.Attachments)
                {
                    files.Remove(attachment);
                }

                context.Worklogs.Remove(worklog);

                return worklog;
            },
            cancellationToken);
    }
}
