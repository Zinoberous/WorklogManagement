using Microsoft.EntityFrameworkCore;
using WorklogManagement.Domain;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private static readonly Dictionary<string, string> _workTimeAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { nameof(WorkTime.Type), nameof(WorkTime.WorkTimeTypeId) },
        { nameof(WorkTime.Expected), nameof(WorkTime.ExpectedSeconds) },
        { nameof(WorkTime.Actual), nameof(WorkTime.ActualSeconds) },
    };

    public async Task<List<WorkTimeTypeLookup>> GetWorkTimeTypesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.WorkTimeTypes
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<WorkTime> GetWorkTimeByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await context.WorkTimes
            .SingleAsync(x => x.Id == id, cancellationToken);

        return item;
    }

    public async Task<Page<WorkTime>> GetWorkTimesAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await PageQuery.ReadAsync(
            context.WorkTimes.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _workTimeAliases,
            cancellationToken);
    }

    public async Task<List<DateOnly>> GetDatesWithWorkTimesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var dates = await context.WorkTimes
            .Select(x => x.Date)
            .Distinct()
            .ToListAsync(cancellationToken);

        return dates;
    }

    public async Task<WorkTime> SaveWorkTimeAsync(WorkTime workTime, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await context.WorkTimes
            .SingleOrDefaultAsync(x => x.Id == workTime.Id, cancellationToken);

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
            await context.SaveChangesAsync(cancellationToken);

            return created;
        }

        existing.Type = workTime.Type;
        existing.Date = workTime.Date;
        existing.Expected = workTime.Expected;
        existing.Actual = workTime.Actual;
        existing.Note = workTime.Note;

        await context.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task DeleteWorkTimeAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await context.WorkTimes
            .SingleAsync(x => x.Id == id, cancellationToken);

        context.WorkTimes.Remove(item);

        await context.SaveChangesAsync(cancellationToken);
    }
}
