using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data;
using WorklogManagement.Shared;
using WorklogManagement.Data.Absences;

namespace WorklogManagement.API.Absences;

internal static class AbsenceEndpoints
{
    private static readonly Dictionary<string, string> _aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { nameof(Absence.Type), nameof(Absence.AbsenceTypeId) },
        { nameof(Absence.Duration), nameof(Absence.DurationSeconds) },
    };

    internal static IEndpointRouteBuilder RegisterAbsenceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/absences").WithTags("Absences");

        group.MapGet("", GetAbsencesAsync);
        group.MapGet("/types", GetAbsenceTypesAsync);
        group.MapGet("/{id}", GetAbsenceByIdAsync);
        group.MapGet("/dates", GetDatesWithAbsencesAsync);
        group.MapPost("", SaveAbsenceAsync);
        group.MapDelete("/{id}", DeleteAbsenceAsync);

        return app;
    }

    private static Task<List<AbsenceTypeLookup>> GetAbsenceTypesAsync(
        WorklogManagementDbContext context,
        CancellationToken cancellationToken)
    {
        return context.AbsenceTypes
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    private static Task<Page<Absence>> GetAbsencesAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        return PageQuery.ReadAsync(
            context.Absences.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _aliases,
            cancellationToken);
    }

    private static async Task<Absence> GetAbsenceByIdAsync(WorklogManagementDbContext context, int id)
    {
        var item = await context.Absences
            .SingleAsync(x => x.Id == id);

        return item;
    }

    private static async Task<IEnumerable<DateOnly>> GetDatesWithAbsencesAsync(WorklogManagementDbContext context)
    {
        var dates = await context.Absences
            .Select(x => x.Date)
            .Distinct()
            .ToListAsync();

        return dates;
    }

    private static async Task<Absence> SaveAbsenceAsync(WorklogManagementDbContext context, Absence absence)
    {
        var existing = await context.Absences.SingleOrDefaultAsync(x => x.Id == absence.Id);

        if (existing is null)
        {
            var created = new Absence
            {
                Type = absence.Type,
                Date = absence.Date,
                Duration = absence.Duration,
                Note = absence.Note,
            };

            context.Absences.Add(created);
            await context.SaveChangesAsync();

            return created;
        }

        existing.Type = absence.Type;
        existing.Date = absence.Date;
        existing.Duration = absence.Duration;
        existing.Note = absence.Note;

        await context.SaveChangesAsync();

        return existing;
    }

    private static async Task DeleteAbsenceAsync(WorklogManagementDbContext context, int id)
    {
        var item = await context.Absences
            .SingleAsync(x => x.Id == id);

        context.Absences.Remove(item);

        await context.SaveChangesAsync();
    }
}
