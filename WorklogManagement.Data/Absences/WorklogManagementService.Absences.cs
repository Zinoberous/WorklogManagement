using Microsoft.EntityFrameworkCore;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Absences;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private static readonly Dictionary<string, string> _absenceAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        { nameof(Absence.Type), nameof(Absence.AbsenceTypeId) },
        { nameof(Absence.Duration), nameof(Absence.DurationSeconds) },
    };

    public async Task<List<AbsenceTypeLookup>> GetAbsenceTypesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.AbsenceTypes
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Absence> GetAbsenceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await context.Absences
            .SingleAsync(x => x.Id == id, cancellationToken);

        return item;
    }

    public async Task<Page<Absence>> GetAbsencesAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await PageQuery.ReadAsync(
            context.Absences.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _absenceAliases,
            cancellationToken);
    }

    public async Task<List<DateOnly>> GetDatesWithAbsencesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var dates = await context.Absences
            .Select(x => x.Date)
            .Distinct()
            .ToListAsync(cancellationToken);

        return dates;
    }

    public async Task<Absence> SaveAbsenceAsync(Absence absence, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await context.Absences
            .SingleOrDefaultAsync(x => x.Id == absence.Id, cancellationToken);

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
            await context.SaveChangesAsync(cancellationToken);

            return created;
        }

        existing.Type = absence.Type;
        existing.Date = absence.Date;
        existing.Duration = absence.Duration;
        existing.Note = absence.Note;

        await context.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task DeleteAbsenceAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await context.Absences
            .SingleAsync(x => x.Id == id, cancellationToken);

        context.Absences.Remove(item);

        await context.SaveChangesAsync(cancellationToken);
    }
}
