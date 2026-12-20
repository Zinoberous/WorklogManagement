using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.API.Worklogs;

internal static partial class WorklogEndpoints
{
    private static void RegisterWorklogAttachmentEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("", GetWorklogAttachmentsAsync);
        group.MapGet("/{id}", GetWorklogAttachmentAsync);
        group.MapPost("", SaveWorklogAttachmentAsync);
        group.MapDelete("/{id}", DeleteWorklogAttachmentAsync);
    }

    private static Task<WorklogAttachment> SaveWorklogAttachmentAsync(
        IWorklogManagementService service,
        WorklogAttachment item,
        CancellationToken cancellationToken)
        => service.SaveWorklogAttachmentAsync(item, cancellationToken);

    private static Task<Page<WorklogAttachment>> GetWorklogAttachmentsAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetWorklogAttachmentsAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<WorklogAttachment> GetWorklogAttachmentAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.GetWorklogAttachmentByIdAsync(id, cancellationToken);

    private static Task DeleteWorklogAttachmentAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.DeleteWorklogAttachmentAsync(id, cancellationToken);
}
