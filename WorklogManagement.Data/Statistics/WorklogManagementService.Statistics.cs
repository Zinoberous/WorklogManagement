using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Statistics;
using WorklogManagement.Domain.Absences;
using WorklogManagement.Domain.Statistics;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    public async Task<OvertimeInfo> GetOvertime(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var totalOvertime = TimeSpan.Zero;
        var officeOvertime = TimeSpan.Zero;
        var mobileOvertime = TimeSpan.Zero;

        var workTimes = await context.WorkTimes
            .Where(x => x.ActualSeconds != x.ExpectedSeconds)
            .Select(x => new { x.Expected, x.Actual, x.WorkTimeTypeId })
            .ToListAsync(cancellationToken);

        object lockObj = new();

        workTimes.AsParallel().ForAll(entry =>
        {
            var expected = entry.Expected;
            var actual = entry.Actual;

            var overtime = actual - expected;

            lock (lockObj)
            {
                totalOvertime += overtime;

                if (entry.WorkTimeTypeId == (int)WorkTimeType.Office)
                {
                    officeOvertime += overtime;
                }
                else if (entry.WorkTimeTypeId == (int)WorkTimeType.Mobile)
                {
                    mobileOvertime += overtime;
                }
            }
        });

        return new()
        {
            Total = totalOvertime,
            Office = officeOvertime,
            Mobile = mobileOvertime,
        };
    }

    public async Task<Dictionary<CalendarEntryType, int>> GetCalendarStatistics(int? year = null, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        Task<int> CountDistinctDatesAsync(IQueryable<CalendarEntry> entries)
        {
            return entries
                .Select(x => x.Date)
                .Distinct()
                .CountAsync(cancellationToken);
        }

        var rawEntries = context
            .WorkTimes.Select(x => new
            {
                Type = nameof(WorkTime),
                TypeId = x.WorkTimeTypeId,
                x.Date,
                DurationSeconds = x.ActualSeconds,
            })
            .Union(context.Absences.Select(x => new
            {
                Type = nameof(Absence),
                TypeId = x.AbsenceTypeId,
                x.Date,
                x.DurationSeconds,
            }));

        var calendarEntries = rawEntries
            .Where(x => year == null || x.Date.Year == year)
            .Select(x => new CalendarEntry
            {
                Type = x.Type,
                TypeId = x.TypeId,
                Date = x.Date,
                DurationSeconds = x.DurationSeconds,
            });

        Dictionary<CalendarEntryType, IQueryable<CalendarEntry>> entries = new()
        {
            [CalendarEntryType.Workday] = calendarEntries,
            [CalendarEntryType.Office] = calendarEntries
                .Where(x =>
                    x.Type == nameof(WorkTime)
                    && x.TypeId == (int)WorkTimeType.Office
                    && x.DurationSeconds > 0),
            [CalendarEntryType.Mobile] = calendarEntries
                .Where(x =>
                    x.Type == nameof(WorkTime)
                    && x.TypeId == (int)WorkTimeType.Mobile
                    && x.DurationSeconds > 0),
            [CalendarEntryType.TimeCompensation] = calendarEntries
                .Where(x =>
                    x.Type == nameof(WorkTime)
                    && x.DurationSeconds == 0),
            [CalendarEntryType.Holiday] = calendarEntries
                .Where(x =>
                    x.Type == nameof(Absence)
                    && x.TypeId == (int)AbsenceType.Holiday),
            [CalendarEntryType.Vacation] = calendarEntries
                .Where(x =>
                    x.Type == nameof(Absence)
                    && x.TypeId == (int)AbsenceType.Vacation),
            [CalendarEntryType.Ill] = calendarEntries
                .Where(x =>
                    x.Type == nameof(Absence)
                    && x.TypeId == (int)AbsenceType.Ill)
        };

        Dictionary<CalendarEntryType, int> result = [];

        foreach (var entry in entries)
        {
            result[entry.Key] = await CountDistinctDatesAsync(entry.Value);
        }

        return result;
    }

    public async Task<Dictionary<TicketStatus, int>> GetTicketStatistics(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var statistics = await context.Tickets
            .GroupBy(x => x.TicketStatusId)
            .ToDictionaryAsync(x => (TicketStatus)x.Key, x => x.Count(), cancellationToken);

        var ticketStatuses = Enum.GetValues<TicketStatus>();

        foreach (var status in ticketStatuses)
        {
            if (!statistics.ContainsKey(status))
            {
                statistics[status] = 0;
            }
        }

        return statistics;
    }
}
