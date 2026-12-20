using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.API.Tickets;

internal static partial class TicketEndpoints
{
    private static void RegisterStatusLogEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("", GetStatusLogsAsync);
        group.MapGet("/{id}", GetStatusLogAsync);
        group.MapPost("", SaveStatusLogAsync);
    }

    private static Task<Page<TicketStatusLog>> GetStatusLogsAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetTicketStatusLogsAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<TicketStatusLog> GetStatusLogAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.GetTicketStatusLogByIdAsync(id, cancellationToken);

    private static Task<TicketStatusLog> SaveStatusLogAsync(
        IWorklogManagementService service,
        TicketStatusLog item,
        CancellationToken cancellationToken)
        => service.SaveTicketStatusLogAsync(item, cancellationToken);
}
