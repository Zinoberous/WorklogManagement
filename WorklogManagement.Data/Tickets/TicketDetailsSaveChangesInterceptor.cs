// Dieser Interceptor wurde von KI (OpenAI Codex) geschrieben.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WorklogManagement.Data.Worklogs;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketDetailsSaveChangesInterceptor : SaveChangesInterceptor
{
    private EntityEntry<Ticket>[] _ticketsToRefresh = [];

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        CaptureTickets(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        CaptureTickets(eventData.Context);
        return ValueTask.FromResult(result);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        var ticketIds = TakeTicketIds();
        if (result > 0 && ticketIds.Length > 0 && eventData.Context is { } context)
        {
            RefreshTrackedValues(context, [.. QueryValues(context, ticketIds)]);
        }

        return result;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        var ticketIds = TakeTicketIds();
        if (result > 0 && ticketIds.Length > 0 && eventData.Context is { } context)
        {
            var values = await QueryValues(context, ticketIds).ToListAsync(cancellationToken);
            RefreshTrackedValues(context, values);
        }

        return result;
    }

    private void CaptureTickets(DbContext? context)
    {
        _ticketsToRefresh = [];
        if (context is null)
        {
            return;
        }

        var affectedTicketIds = new HashSet<int>();
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is not (TicketStatusLog or Worklog))
            {
                continue;
            }

            const string ticketId = nameof(TicketStatusLog.TicketId);
            switch (entry.State)
            {
                case EntityState.Added:
                    affectedTicketIds.Add(entry.CurrentValues.GetValue<int>(ticketId));
                    break;
                case EntityState.Modified:
                    affectedTicketIds.Add(entry.CurrentValues.GetValue<int>(ticketId));
                    affectedTicketIds.Add(entry.OriginalValues.GetValue<int>(ticketId));
                    break;
                case EntityState.Deleted:
                    affectedTicketIds.Add(entry.OriginalValues.GetValue<int>(ticketId));
                    break;
            }
        }

        _ticketsToRefresh = [.. context.ChangeTracker.Entries<Ticket>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified
                || (entry.State == EntityState.Unchanged && affectedTicketIds.Contains(entry.Entity.Id)))];
    }

    private int[] TakeTicketIds()
    {
        var tickets = _ticketsToRefresh;
        _ticketsToRefresh = [];
        return [.. tickets.Select(ticket => ticket.Property(x => x.Id).CurrentValue).Distinct()];
    }

    private static IQueryable<TicketDetails> QueryValues(DbContext context, int[] ticketIds)
    {
        return context.Set<TicketDetails>()
            .AsNoTracking()
            .Where(values => ticketIds.Contains(values.TicketId));
    }

    private static void RefreshTrackedValues(DbContext context, List<TicketDetails> values)
    {
        var trackedValues = context.ChangeTracker.Entries<TicketDetails>()
            .ToDictionary(entry => entry.Entity.TicketId);

        var tickets = context.ChangeTracker.Entries<Ticket>()
            .ToDictionary(entry => entry.Entity.Id, entry => entry.Entity);

        foreach (var value in values)
        {
            if (trackedValues.TryGetValue(value.TicketId, out var entry))
            {
                entry.CurrentValues.SetValues(value);
                entry.OriginalValues.SetValues(value);
                entry.State = EntityState.Unchanged;
                tickets[value.TicketId].Details = entry.Entity;
            }
            else
            {
                context.Attach(value);
            }
        }
    }
}
