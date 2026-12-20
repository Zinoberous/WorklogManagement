using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.API.WorkTimes;

internal static class WorkTimeEndpoints
{
    internal static IEndpointRouteBuilder RegisterWorkTimeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/worktimes").WithTags("WorkTimes");

        group.MapGet("", GetWorkTimesAsync);
        group.MapGet("/types", GetWorkTimeTypesAsync);
        group.MapGet("/{id}", GetWorkTimeByIdAsync);
        group.MapGet("/dates", GetDatesWithWorkTimesAsync);
        group.MapPost("", SaveWorkTimeAsync);
        group.MapDelete("/{id}", DeleteWorkTimeAsync);

        return app;
    }

    private static Task<List<WorkTimeTypeLookup>> GetWorkTimeTypesAsync(
        IWorklogManagementService service,
        CancellationToken cancellationToken)
        => service.GetWorkTimeTypesAsync(cancellationToken);

    private static Task<Page<WorkTime>> GetWorkTimesAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetWorkTimesAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<WorkTime> GetWorkTimeByIdAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken = default)
        => service.GetWorkTimeByIdAsync(id, cancellationToken);

    private static Task<List<DateOnly>> GetDatesWithWorkTimesAsync(
        IWorklogManagementService service,
        CancellationToken cancellationToken = default)
        => service.GetDatesWithWorkTimesAsync(cancellationToken);

    private static Task<WorkTime> SaveWorkTimeAsync(
        IWorklogManagementService service,
        WorkTime workTime,
        CancellationToken cancellationToken = default)
        => service.SaveWorkTimeAsync(workTime, cancellationToken);

    private static Task DeleteWorkTimeAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken = default)
        => service.DeleteWorkTimeAsync(id, cancellationToken);
}
