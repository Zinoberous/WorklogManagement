using Microsoft.EntityFrameworkCore;
using WorklogManagement.API.Worklogs;
using WorklogManagement.Data;
using WorklogManagement.Data.Tickets;
using WorklogManagement.Shared;

namespace WorklogManagement.API.Tickets;

internal static partial class TicketEndpoints
{
    private static readonly Dictionary<string, string> _ticketAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(Ticket.Status)] = nameof(Ticket.TicketStatusId),
    };

    internal static IEndpointRouteBuilder RegisterTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets").WithTags("Tickets");

        group.MapGet("", GetTicketsAsync);
        group.MapGet("/statuses", GetTicketStatusesAsync);
        group.MapGet("/{id}", GetTicketAsync);
        group.MapPost("", SaveTicketAsync);
        group.MapDelete("/{id}", DeleteTicketAsync);

        RegisterAttachmentEndpoints(group.MapGroup("/ticketAttachments"));

        RegisterStatusLogEndpoints(group.MapGroup("/ticketStatusLogs"));

        return app;
    }

    private static Task<List<TicketStatusLookup>> GetTicketStatusesAsync(
        WorklogManagementDbContext context,
        CancellationToken cancellationToken)
    {
        return context.TicketStatuses
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    private static async Task<Page<Ticket>> GetTicketsAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        var page = await PageQuery.ReadAsync(
            context.Tickets.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _ticketAliases,
            cancellationToken);

        await LoadAttachmentsAsync(page.Items.SelectMany(ticket => ticket.Attachments), cancellationToken);

        return page;
    }

    private static async Task<Ticket> GetTicketAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        var ticket = await context.Tickets
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        await LoadAttachmentsAsync(ticket.Attachments, cancellationToken);

        return ticket;
    }

    private static Task<Ticket> SaveTicketAsync(WorklogManagementDbContext context, TicketUpsertRequest item, CancellationToken cancellationToken)
    {
        return SaveAttachmentChangesAsync(
            context,
            async files =>
            {
                var reference = item.Ref is null
                ? null
                : await context
                    .Set<RefTicket>()
                    .SingleAsync(x => x.Id == item.Ref.Id, cancellationToken);

                var ticket = await context.Tickets
                    .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

                if (ticket is null)
                {
                    ticket = new Ticket { Title = item.Title, Status = item.Status };
                    context.Tickets.Add(ticket);
                }

                ticket.Ref = reference;
                ticket.Title = item.Title;
                ticket.Description = item.Description;
                ticket.Status = item.Status;
                ticket.StatusNote = item.StatusNote;

                await context.SaveChangesAsync(cancellationToken);

                await files.SynchronizeAsync(
                    context.TicketAttachments,
                    ticket.Attachments,
                    item.Attachments,
                    ticket.Id,
                    cancellationToken);

                return ticket;
            },
            cancellationToken);
    }

    private static async Task DeleteTicketAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        await SaveAttachmentChangesAsync(
            context,
            async files =>
            {
                var ticket = await context.Tickets
                    .SingleAsync(x => x.Id == id, cancellationToken);

                foreach (var attachment in ticket.Attachments)
                {
                    files.Remove(attachment);
                }

                var worklogAttachments = await context.WorklogAttachments
                    .Where(attachment => context.Worklogs.Any(worklog => worklog.Id == attachment.WorklogId && worklog.TicketId == id))
                    .ToListAsync(cancellationToken);

                foreach (var attachment in worklogAttachments)
                {
                    files.Remove(WorklogEndpoints.GetAttachmentPath(attachment));
                }

                context.Tickets.Remove(ticket);

                return ticket;
            },
            cancellationToken);
    }
}
