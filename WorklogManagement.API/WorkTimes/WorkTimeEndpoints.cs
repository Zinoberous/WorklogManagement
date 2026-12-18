using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data;
using WorklogManagement.Shared;
using WorklogManagement.Data.WorkTimes;

namespace WorklogManagement.API.WorkTimes;

internal static class WorkTimeEndpoints
{
    private static readonly Dictionary<string, string> _aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { nameof(WorkTime.Type), nameof(WorkTime.WorkTimeTypeId) },
        { nameof(WorkTime.Expected), nameof(WorkTime.ExpectedSeconds) },
        { nameof(WorkTime.Actual), nameof(WorkTime.ActualSeconds) },
    };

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
        WorklogManagementDbContext context,
        CancellationToken cancellationToken)
    {
        return context.WorkTimeTypes
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    private static Task<Page<WorkTime>> GetWorkTimesAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        return PageQuery.ReadAsync(
            context.WorkTimes.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _aliases,
            cancellationToken);
    }

    private static async Task<WorkTime> GetWorkTimeByIdAsync(WorklogManagementDbContext context, int id)
    {
        var item = await context.WorkTimes
            .SingleAsync(x => x.Id == id);

        return item;
    }

    private static async Task<IEnumerable<DateOnly>> GetDatesWithWorkTimesAsync(WorklogManagementDbContext context)
    {
        var dates = await context.WorkTimes
            .Select(x => x.Date)
            .Distinct()
            .ToListAsync();

        return dates;
    }

    private static async Task<WorkTime> SaveWorkTimeAsync(WorklogManagementDbContext context, WorkTime workTime)
    {
        var existing = await context.WorkTimes.SingleOrDefaultAsync(x => x.Id == workTime.Id);

        if (existing is null)
        {
            var created = new WorkTime
            {
                Type = workTime.Type,
                Date = workTime.Date,
                Expected = workTime.Expected,
                Actual = workTime.Actual,
                Note = workTime.Note,
            };

            context.WorkTimes.Add(created);
            await context.SaveChangesAsync();

            return created;
        }

        existing.Type = workTime.Type;
        existing.Date = workTime.Date;
        existing.Expected = workTime.Expected;
        existing.Actual = workTime.Actual;
        existing.Note = workTime.Note;

        await context.SaveChangesAsync();
        return existing;
    }

    private static async Task DeleteWorkTimeAsync(WorklogManagementDbContext context, int id)
    {
        var item = await context.WorkTimes
            .SingleAsync(x => x.Id == id);

        context.WorkTimes.Remove(item);

        await context.SaveChangesAsync();
    }
}
