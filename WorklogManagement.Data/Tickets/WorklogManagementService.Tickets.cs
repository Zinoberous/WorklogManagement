using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Attachments;
using WorklogManagement.Data.Tickets;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private static readonly Dictionary<string, string> _ticketAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(Ticket.Status)] = nameof(Ticket.TicketStatusId),
    };

    public async Task<List<TicketStatusLookup>> GetTicketStatusesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.TicketStatuses
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var ticket = await context.Tickets
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        foreach (var attachment in ticket.Attachments)
        {
            await LoadAttachmentAsync(attachment, cancellationToken);
        }

        return ticket;
    }

    public async Task<Page<Ticket>> GetTicketsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var page = await Page<Ticket>.ReadAsync(
            context.Tickets.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _ticketAliases,
            cancellationToken);

        foreach (var attachment in page.Items.SelectMany(x => x.Attachments))
        {
            await LoadAttachmentAsync(attachment, cancellationToken);
        }

        return page;
    }

    public async Task<Ticket> SaveTicketAsync(TicketUpsertRequest item, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        Ticket ticket;

        AttachmentsDirBackup? backup = null;

        try
        {
            var reference = item.RefId is not null
                ? await context
                    .Set<RefTicket>()
                    .SingleAsync(x => x.Id == item.RefId.Value, cancellationToken)
                : null;

            var existing = await context.Tickets
                .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

            var newStatus = existing is null || existing.Status != item.Status;

            if (existing is null)
            {
                ticket = new()
                {
                    Ref = reference,
                    Title = item.Title,
                    Description = item.Description,
                    Status = item.Status,
                    Attachments = [.. item.Attachments],
                };

                context.Tickets.Add(ticket);
            }
            else
            {
                existing.Ref = reference;
                existing.Title = item.Title;
                existing.Description = item.Description;
                existing.Status = item.Status;

                // gelöschte Anhänge entfernen
                foreach (var attachment in existing.Attachments.ToArray())
                {
                    if (!item.Attachments.Any(x => x.Id == attachment.Id))
                    {
                        existing.Attachments.Remove(attachment);
                    }
                }

                // neue Anhänge hinzufügen oder bestehende aktualisieren
                foreach (var attachment in item.Attachments)
                {
                    if (attachment.Id == 0)
                    {
                        existing.Attachments.Add(attachment);
                    }
                    else
                    {
                        var existingAttachment = existing.Attachments.Single(x => x.Id == attachment.Id);

                        existingAttachment.Comment = attachment.Comment;

                        await LoadAttachmentAsync(existingAttachment, cancellationToken);
                    }
                }

                ticket = existing;
            }

            await context.SaveChangesAsync(cancellationToken);

            var lastStatusLog = newStatus
                ? null
                : await context.TicketStatusLogs
                    .Where(x => x.TicketId == ticket.Id)
                    .OrderByDescending(x => x.StartedAt)
                    .ThenByDescending(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

            if (lastStatusLog is null)
            {
                TicketStatusLog ticketStatusLog = new()
                {
                    TicketId = ticket.Id,
                    Status = item.Status,
                    Note = item.StatusNote,
                };

                context.TicketStatusLogs.Add(ticketStatusLog);
            }
            else if (lastStatusLog.Note != item.StatusNote)
            {
                lastStatusLog.Note = item.StatusNote;
            }

            await context.SaveChangesAsync(cancellationToken);

            ticket.Details = await context.Set<TicketDetails>()
                .AsNoTracking()
                .SingleAsync(details => details.TicketId == ticket.Id, cancellationToken);

            var attachmentsDirectory = GetAttachmentsDirectory(ticket);

            backup = AttachmentsDirBackup.Create(attachmentsDirectory);

            if (Directory.Exists(attachmentsDirectory))
            {
                Directory.Delete(attachmentsDirectory, recursive: true);
            }

            foreach (var attachment in ticket.Attachments)
            {
                await SaveAttachmentAsync(attachment, cancellationToken);
            }
        }
        catch
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            finally
            {
                backup?.Rollback();
            }

            throw;
        }

        await transaction.CommitAsync(CancellationToken.None);

        backup?.Delete();

        return ticket;
    }

    public async Task DeleteTicketAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        List<AttachmentsDirBackup> backups = [];

        try
        {
            var ticket = await context.Tickets
                .IgnoreAutoIncludes()
                .SingleAsync(x => x.Id == id, cancellationToken);

            var worklogIds = await context.Worklogs
                .Where(x => x.TicketId == id)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            context.Tickets.Remove(ticket);

            await context.SaveChangesAsync(cancellationToken);

            var directories = worklogIds
                .Select(worklogId => GetAttachmentsDirectory(AttachmentsWorklogsDirectory, worklogId))
                .Prepend(GetAttachmentsDirectory(ticket));

            foreach (var directory in directories)
            {
                backups.Add(AttachmentsDirBackup.Create(directory));

                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, recursive: true);
                }
            }
        }
        catch
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            finally
            {
                backups.ForEach(x => x.Rollback());
            }

            throw;
        }

        await transaction.CommitAsync(CancellationToken.None);

        backups.ForEach(x => x.Delete());
    }
}
