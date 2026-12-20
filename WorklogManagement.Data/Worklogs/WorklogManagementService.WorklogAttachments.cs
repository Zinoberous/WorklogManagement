using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Attachments;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    public async Task<WorklogAttachment> GetWorklogAttachmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var attachment = await context.WorklogAttachments
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        await LoadAttachmentAsync(attachment, cancellationToken);

        return attachment;
    }

    public async Task<Page<WorklogAttachment>> GetWorklogAttachmentsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var page = await PageQuery.ReadAsync(
            context.WorklogAttachments.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            cancellationToken: cancellationToken);

        foreach (var attachment in page.Items)
        {
            await LoadAttachmentAsync(attachment, cancellationToken);
        }

        return page;
    }

    public async Task<WorklogAttachment> SaveWorklogAttachmentAsync(WorklogAttachment item, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        WorklogAttachment attachment;

        try
        {
            var existing = await context.WorklogAttachments
                .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

            var newAttachment = existing is null;

            if (existing is null)
            {
                attachment = new()
                {
                    WorklogId = item.WorklogId,
                    Name = item.Name,
                    Comment = item.Comment,
                    Data = item.Data,
                };

                context.WorklogAttachments.Add(attachment);
            }
            else
            {
                existing.Comment = item.Comment;

                await LoadAttachmentAsync(existing, cancellationToken);

                attachment = existing;
            }

            await context.SaveChangesAsync(cancellationToken);

            if (newAttachment)
            {
                await SaveAttachmentAsync(attachment, cancellationToken);
            }
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);

            throw;
        }

        await transaction.CommitAsync(CancellationToken.None);

        return attachment;
    }

    public async Task DeleteWorklogAttachmentAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        AttachmentFileBackup? backup = null;

        try
        {
            var attachment = await context.WorklogAttachments
                .SingleAsync(x => x.Id == id, cancellationToken);

            context.WorklogAttachments.Remove(attachment);

            await context.SaveChangesAsync(cancellationToken);

            var attachmentPath = GetAttachmentPath(attachment);

            backup = AttachmentFileBackup.Create(attachmentPath);

            if (File.Exists(attachmentPath))
            {
                File.Delete(attachmentPath);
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
