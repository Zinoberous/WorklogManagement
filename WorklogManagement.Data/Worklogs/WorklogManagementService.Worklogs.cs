using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Attachments;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private static readonly Dictionary<string, string> _worklogAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(Worklog.TimeSpent)] = nameof(Worklog.TimeSpentSeconds),
    };

    public async Task<Worklog> GetWorklogByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var worklog = await context.Worklogs
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        foreach (var attachment in worklog.Attachments)
        {
            await LoadAttachmentAsync(attachment, cancellationToken);
        }

        return worklog;
    }

    public async Task<Page<Worklog>> GetWorklogsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var page = await PageQuery.ReadAsync(
            context.Worklogs.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            _worklogAliases,
            cancellationToken);

        foreach (var attachment in page.Items.SelectMany(x => x.Attachments))
        {
            await LoadAttachmentAsync(attachment, cancellationToken);
        }

        return page;
    }

    public async Task<Worklog> SaveWorklogAsync(WorklogUpsertRequest item, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        Worklog worklog;

        AttachmentsDirBackup? backup = null;

        try
        {
            var ticket = await context
                .Set<RefTicket>()
                .SingleAsync(x => x.Id == item.TicketId, cancellationToken);

            var existing = await context.Worklogs
                .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

            if (existing is null)
            {
                worklog = new()
                {
                    Ticket = ticket,
                    Date = item.Date,
                    TimeSpent = item.TimeSpent,
                    Description = item.Description,
                    Attachments = [.. item.Attachments]
                };

                context.Worklogs.Add(worklog);
            }
            else
            {
                existing.Ticket = ticket;
                existing.Date = item.Date;
                existing.TimeSpent = item.TimeSpent;
                existing.Description = item.Description;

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

                worklog = existing;
            }

            await context.SaveChangesAsync(cancellationToken);

            var attachmentsDirectory = GetAttachmentsDirectory(worklog);

            backup = AttachmentsDirBackup.Create(attachmentsDirectory);

            if (Directory.Exists(attachmentsDirectory))
            {
                Directory.Delete(attachmentsDirectory, recursive: true);
            }

            foreach (var attachment in worklog.Attachments)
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

        return worklog;
    }

    public async Task DeleteWorklogAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        AttachmentsDirBackup? backup = null;

        try
        {
            var worklog = await context.Worklogs
                .IgnoreAutoIncludes()
                .SingleAsync(x => x.Id == id, cancellationToken);

            context.Worklogs.Remove(worklog);

            await context.SaveChangesAsync(cancellationToken);

            var attachmentsDirectory = GetAttachmentsDirectory(worklog);

            backup = AttachmentsDirBackup.Create(attachmentsDirectory);

            if (Directory.Exists(attachmentsDirectory))
            {
                Directory.Delete(attachmentsDirectory, recursive: true);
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
    }
}
