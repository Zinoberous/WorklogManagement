using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data;
using WorklogManagement.Data.Tickets;
using WorklogManagement.Shared;

namespace WorklogManagement.API.Tickets;

internal static partial class TicketEndpoints
{
    private static readonly Dictionary<string, string> _statusLogAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(TicketStatusLog.Status)] = nameof(TicketStatusLog.TicketStatusId),
    };

    private static void RegisterStatusLogEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("", GetStatusLogsAsync);
        group.MapGet("/{id}", GetStatusLogAsync);
        group.MapPost("", SaveStatusLogAsync);
    }

    private static Task<Page<TicketStatusLog>> GetStatusLogsAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        return PageQuery.ReadAsync(
            context.TicketStatusLogs.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _statusLogAliases,
            cancellationToken);
    }

    private static Task<TicketStatusLog> GetStatusLogAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
        => context.TicketStatusLogs.AsNoTracking().SingleAsync(log => log.Id == id, cancellationToken);

    private static async Task<TicketStatusLog> SaveStatusLogAsync(
        WorklogManagementDbContext context,
        TicketStatusLog item,
        CancellationToken cancellationToken)
    {
        var log = await context.TicketStatusLogs
            .SingleAsync(x => x.Id == item.Id, cancellationToken);

        log.Note = item.Note;

        await context.SaveChangesAsync(cancellationToken);

        return await GetStatusLogAsync(context, log.Id, cancellationToken);
    }
}
