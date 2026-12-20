using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Attachments;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    public async Task<TicketAttachment> GetTicketAttachmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var attachment = await context.TicketAttachments
            .AsNoTracking()
            .SingleAsync(x => x.Id == id, cancellationToken);

        await LoadAttachmentAsync(attachment, cancellationToken);

        return attachment;
    }

    public async Task<Page<TicketAttachment>> GetTicketAttachmentsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var page = await PageQuery.ReadAsync(
            context.TicketAttachments.AsNoTracking(),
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

    public async Task<TicketAttachment> SaveTicketAttachmentAsync(TicketAttachment item, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        TicketAttachment attachment;

        try
        {
            var existing = await context.TicketAttachments
                .SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);

            var newAttachment = existing is null;

            if (existing is null)
            {
                attachment = new()
                {
                    TicketId = item.TicketId,
                    Name = item.Name,
                    Comment = item.Comment,
                    Data = item.Data,
                };

                context.TicketAttachments.Add(attachment);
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

    public async Task DeleteTicketAttachmentAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        AttachmentFileBackup? backup = null;

        try
        {
            var attachment = await context.TicketAttachments
                .SingleAsync(x => x.Id == id, cancellationToken);

            context.TicketAttachments.Remove(attachment);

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
