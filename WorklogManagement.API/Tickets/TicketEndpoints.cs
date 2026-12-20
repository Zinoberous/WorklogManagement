using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.API.Tickets;

internal static partial class TicketEndpoints
{
    internal static IEndpointRouteBuilder RegisterTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets").WithTags("Tickets");

        group.MapGet("", GetTicketsAsync);
        group.MapGet("/statuses", GetTicketStatusesAsync);
        group.MapGet("/{id}", GetTicketAsync);
        group.MapPost("", SaveTicketAsync);
        group.MapDelete("/{id}", DeleteTicketAsync);

        RegisterTicketAttachmentEndpoints(group.MapGroup("/ticketAttachments"));

        RegisterStatusLogEndpoints(group.MapGroup("/ticketStatusLogs"));

        return app;
    }

    private static Task<List<TicketStatusLookup>> GetTicketStatusesAsync(
        IWorklogManagementService service,
        CancellationToken cancellationToken)
        => service.GetTicketStatusesAsync(cancellationToken);

    private static Task<Page<Ticket>> GetTicketsAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetTicketsAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<Ticket> GetTicketAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.GetTicketByIdAsync(id, cancellationToken);

    private static Task<Ticket> SaveTicketAsync(
        IWorklogManagementService service,
        TicketUpsertRequest item,
        CancellationToken cancellationToken)
        => service.SaveTicketAsync(item, cancellationToken);

    private static Task DeleteTicketAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.DeleteTicketAsync(id, cancellationToken);
}
