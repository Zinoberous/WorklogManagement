using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.API.Tickets;

internal static partial class TicketEndpoints
{
    private static void RegisterTicketAttachmentEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("", GetTicketAttachmentsAsync);
        group.MapGet("/{id}", GetTicketAttachmentAsync);
        group.MapPost("", SaveTicketAttachmentAsync);
        group.MapDelete("/{id}", DeleteTicketAttachmentAsync);
    }

    private static Task<TicketAttachment> SaveTicketAttachmentAsync(
        IWorklogManagementService service,
        TicketAttachment item,
        CancellationToken cancellationToken)
        => service.SaveTicketAttachmentAsync(item, cancellationToken);

    private static Task<Page<TicketAttachment>> GetTicketAttachmentsAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetTicketAttachmentsAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<TicketAttachment> GetTicketAttachmentAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.GetTicketAttachmentByIdAsync(id, cancellationToken);

    private static Task DeleteTicketAttachmentAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.DeleteTicketAttachmentAsync(id, cancellationToken);
}
