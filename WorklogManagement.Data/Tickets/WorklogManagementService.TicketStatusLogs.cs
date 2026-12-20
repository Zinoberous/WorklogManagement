using Microsoft.EntityFrameworkCore;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private static readonly Dictionary<string, string> _statusLogAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(TicketStatusLog.Status)] = nameof(TicketStatusLog.TicketStatusId),
    };

    public async Task<TicketStatusLog> GetTicketStatusLogByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.TicketStatusLogs
            .AsNoTracking()
            .SingleAsync(log => log.Id == id, cancellationToken);
    }

    public async Task<Page<TicketStatusLog>> GetTicketStatusLogsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await PageQuery.ReadAsync(
            context.TicketStatusLogs.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _statusLogAliases,
            cancellationToken);
    }

    public async Task<TicketStatusLog> SaveTicketStatusLogAsync(TicketStatusLog item, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var log = await context.TicketStatusLogs
            .SingleAsync(x => x.Id == item.Id, cancellationToken);

        log.Note = item.Note;

        await context.SaveChangesAsync(cancellationToken);

        return await context.TicketStatusLogs
            .AsNoTracking()
            .SingleAsync(x => x.Id == log.Id, cancellationToken);
    }
}
