// Dieser Interceptor wurde von KI (OpenAI Codex) geschrieben.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketStatusLogSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly List<TicketStatusLog> _newLogs = [];
    private readonly List<(PropertyEntry<TicketStatusLog, string?> Property, string? Note, bool IsModified)> _noteEdits = [];

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is { } context)
        {
            PrepareChangesAsync(context, useAsync: false, CancellationToken.None).GetAwaiter().GetResult();
        }

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context)
        {
            await PrepareChangesAsync(context, useAsync: true, cancellationToken);
        }

        return result;
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        ClearPreparedChanges();
        return result;
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
        => ValueTask.FromResult(SavedChanges(eventData, result));

    private async ValueTask PrepareChangesAsync(DbContext context, bool useAsync, CancellationToken cancellationToken)
    {
        // Rebuild changes staged by a failed save from the current ticket values.
        foreach (var log in _newLogs)
        {
            context.Entry(log).State = EntityState.Detached;
        }

        foreach (var (property, note, isModified) in _noteEdits)
        {
            property.CurrentValue = note;
            property.IsModified = isModified;
        }

        ClearPreparedChanges();

        var noteChanges = new List<Ticket>();
        foreach (var entry in context.ChangeTracker.Entries<Ticket>().ToArray())
        {
            var ticket = entry.Entity;
            var status = entry.Property(x => x.TicketStatusId);
            if (entry.State == EntityState.Added || (status.IsModified && status.CurrentValue != status.OriginalValue))
            {
                AddLog(context, ticket);
            }
            else if (entry.State is EntityState.Unchanged or EntityState.Modified
                && ticket.StatusNote != ticket.Details?.StatusNote)
            {
                noteChanges.Add(ticket);
            }
        }

        if (noteChanges.Count == 0)
        {
            return;
        }

        var ids = noteChanges.Select(ticket => ticket.Id).ToArray();
        var query = context.Set<TicketStatusLog>()
            .AsTracking()
            .Where(log => ids.Contains(log.TicketId))
            .GroupBy(log => log.TicketId)
            .Select(logs => logs.OrderByDescending(log => log.StartedAt)
                .ThenByDescending(log => log.Id)
                .First());

        var latestLogs = useAsync
            ? await query.ToDictionaryAsync(log => log.TicketId, cancellationToken)
            : query.ToDictionary(log => log.TicketId);

        foreach (var ticket in noteChanges)
        {
            if (latestLogs.TryGetValue(ticket.Id, out var log))
            {
                var note = context.Entry(log).Property(x => x.Note);
                _noteEdits.Add((note, note.CurrentValue, note.IsModified));
                note.CurrentValue = ticket.StatusNote;
            }
            else
            {
                AddLog(context, ticket);
            }
        }
    }

    private void AddLog(DbContext context, Ticket ticket)
    {
        var ticketId = context.Entry(ticket).Property(x => x.Id);
        var log = new TicketStatusLog
        {
            TicketId = ticketId.CurrentValue,
            Status = ticket.Status,
            Note = ticket.StatusNote,
        };

        var logEntry = context.Add(log);
        if (ticketId.IsTemporary)
        {
            logEntry.Property(x => x.TicketId).IsTemporary = true;
        }

        _newLogs.Add(log);
    }

    private void ClearPreparedChanges()
    {
        _newLogs.Clear();
        _noteEdits.Clear();
    }
}
