using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.API.Worklogs;

internal static partial class WorklogEndpoints
{
    internal static IEndpointRouteBuilder RegisterWorklogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/worklogs").WithTags("Worklogs");

        group.MapGet("", GetWorklogsAsync);
        group.MapGet("/{id}", GetWorklogAsync);
        group.MapPost("", SaveWorklogAsync);
        group.MapDelete("/{id}", DeleteWorklogAsync);

        RegisterWorklogAttachmentEndpoints(group.MapGroup("/worklogAttachments"));

        return app;
    }

    private static Task<Page<Worklog>> GetWorklogsAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetWorklogsAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<Worklog> GetWorklogAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.GetWorklogByIdAsync(id, cancellationToken);

    private static Task<Worklog> SaveWorklogAsync(
        IWorklogManagementService service,
        WorklogUpsertRequest item,
        CancellationToken cancellationToken)
        => service.SaveWorklogAsync(item, cancellationToken);

    private static Task DeleteWorklogAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken)
        => service.DeleteWorklogAsync(id, cancellationToken);
}
