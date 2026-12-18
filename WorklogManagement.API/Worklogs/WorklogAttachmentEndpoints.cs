using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data;
using WorklogManagement.Data.Worklogs;
using WorklogManagement.Shared;

namespace WorklogManagement.API.Worklogs;

internal static partial class WorklogEndpoints
{
    private static void RegisterAttachmentEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("", GetAttachmentsAsync);
        group.MapGet("/{id}", GetAttachmentAsync);
        group.MapPost("", (WorklogManagementDbContext context, WorklogAttachment item, CancellationToken cancellationToken) =>
            SaveAttachmentChangesAsync(context, async files =>
            {
                var attachment = await context.WorklogAttachments.SingleOrDefaultAsync(x => x.Id == item.Id, cancellationToken);
                if (attachment is null)
                {
                    attachment = CreateAttachment(item, item.WorklogId);
                    context.WorklogAttachments.Add(attachment);
                    files.Write(attachment);
                }
                else
                {
                    files.Update(attachment, item);
                }

                return attachment;
            }, cancellationToken));
        group.MapDelete("/{id}", DeleteAttachmentAsync);
    }

    private static async Task<Page<WorklogAttachment>> GetAttachmentsAsync(
        WorklogManagementDbContext context,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        var page = await PageQuery.ReadAsync(
            context.WorklogAttachments.AsNoTracking(),
            sortBy,
            pageSize,
            pageIndex,
            filter,
            cancellationToken: cancellationToken);
        await LoadAttachmentsAsync(page.Items, cancellationToken);
        return page;
    }

    private static async Task<WorklogAttachment> GetAttachmentAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        var attachment = await context.WorklogAttachments.AsNoTracking().SingleAsync(x => x.Id == id, cancellationToken);
        await LoadAttachmentsAsync([attachment], cancellationToken);
        return attachment;
    }

    private static async Task DeleteAttachmentAsync(WorklogManagementDbContext context, int id, CancellationToken cancellationToken)
    {
        await SaveAttachmentChangesAsync(context, async files =>
        {
            var attachment = await context.WorklogAttachments.SingleAsync(x => x.Id == id, cancellationToken);
            files.Remove(attachment);
            context.WorklogAttachments.Remove(attachment);
            return attachment;
        }, cancellationToken);
    }

    private static WorklogAttachment CreateAttachment(WorklogAttachment item, int worklogId) => new()
    {
        WorklogId = worklogId,
        Name = item.Name,
        Comment = item.Comment,
        Data = item.Data,
    };

    private static async Task LoadAttachmentsAsync(
        IEnumerable<WorklogAttachment> attachments,
        CancellationToken cancellationToken)
    {
        foreach (var attachment in attachments)
        {
            attachment.Data = Convert.ToBase64String(await File.ReadAllBytesAsync(GetAttachmentPath(attachment), cancellationToken));
        }
    }

    private static async Task<TResult> SaveAttachmentChangesAsync<TResult>(
        WorklogManagementDbContext context,
        Func<FileChanges, Task<TResult>> change,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        using var files = new FileChanges();
        var result = await change(files);
        await context.SaveChangesAsync(cancellationToken);
        await files.ApplyAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        files.Complete();
        return result;
    }

    internal static string GetAttachmentPath(WorklogAttachment attachment)
    {
        var name = attachment.Name;
        if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || name.IndexOfAny(['/', '\\']) >= 0
            || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Ungültiger Dateiname.", nameof(attachment));
        }

        return Path.Combine(Configuration.AttachmentsBaseDir, "Worklogs", attachment.WorklogId.ToString(), name);
    }

    private sealed class FileChanges : IDisposable
    {
        private readonly Dictionary<string, byte[]?> _changes = [
            with(OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal)];
        private readonly List<(string Path, string? Backup)> _applied = [];
        private bool _committed;

        internal async Task SynchronizeAsync(
            DbSet<WorklogAttachment> attachments,
            ICollection<WorklogAttachment> existing,
            IEnumerable<WorklogAttachment> requested,
            int ownerId,
            CancellationToken cancellationToken)
        {
            var requestedItems = requested.ToList();
            var retained = requestedItems.Where(attachment => attachment.Id != 0).ToDictionary(attachment => attachment.Id);
            var byId = existing.ToDictionary(attachment => attachment.Id);
            var missingIds = retained.Keys.Except(byId.Keys).ToArray();
            if (missingIds.Length != 0)
            {
                var moved = await attachments.Where(attachment => missingIds.Contains(attachment.Id)).ToListAsync(cancellationToken);
                foreach (var attachment in moved)
                {
                    byId.Add(attachment.Id, attachment);
                }
            }
            foreach (var attachment in existing.Where(attachment => !retained.ContainsKey(attachment.Id)).ToArray())
            {
                Remove(attachment);
                attachments.Remove(attachment);
                existing.Remove(attachment);
            }
            var saved = new List<WorklogAttachment>(requestedItems.Count);
            foreach (var input in requestedItems)
            {
                if (byId.TryGetValue(input.Id, out var attachment))
                {
                    var oldPath = GetAttachmentPath(attachment);
                    attachment.WorklogId = ownerId;
                    attachment.Name = input.Name;
                    attachment.Comment = input.Comment;
                    attachment.Data = input.Data;
                    if (!_changes.Comparer.Equals(oldPath, GetAttachmentPath(attachment)))
                    {
                        _changes[oldPath] = null;
                    }
                }
                else
                {
                    attachment = CreateAttachment(input, ownerId);
                    attachments.Add(attachment);
                }
                saved.Add(attachment);
            }
            foreach (var attachment in saved)
            {
                Write(attachment);
            }
        }
        internal void Update(WorklogAttachment attachment, WorklogAttachment input)
        {
            var oldPath = GetAttachmentPath(attachment);
            attachment.WorklogId = input.WorklogId;
            attachment.Name = input.Name;
            attachment.Comment = input.Comment;
            attachment.Data = input.Data;
            var newPath = GetAttachmentPath(attachment);
            if (!_changes.Comparer.Equals(oldPath, newPath))
            {
                _changes[oldPath] = null;
            }
            Write(attachment);
        }
        internal void Write(WorklogAttachment attachment)
        {
            ArgumentNullException.ThrowIfNull(attachment.Data);
            _changes[GetAttachmentPath(attachment)] = Convert.FromBase64String(attachment.Data);
        }
        internal void Remove(WorklogAttachment attachment) => _changes[GetAttachmentPath(attachment)] = null;
        internal async Task ApplyAsync(CancellationToken cancellationToken)
        {
            foreach (var (path, data) in _changes)
            {
                var temporary = path + "." + Guid.NewGuid().ToString("N");
                try
                {
                    if (data is not null)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        await File.WriteAllBytesAsync(temporary, data, cancellationToken);
                    }
                    string? backup = null;
                    if (File.Exists(path))
                    {
                        backup = temporary + ".bak";
                        File.Move(path, backup);
                    }
                    _applied.Add((path, backup));
                    if (data is not null)
                    {
                        File.Move(temporary, path);
                    }
                }
                finally
                {
                    if (File.Exists(temporary))
                    {
                        File.Delete(temporary);
                    }
                }
            }
        }
        internal void Complete() => _committed = true;
        public void Dispose()
        {
            foreach (var (path, backup) in _applied.AsEnumerable().Reverse())
            {
                if (_committed)
                {
                    if (backup is not null)
                    {
                        File.Delete(backup);
                    }
                }
                else
                {
                    File.Delete(path);
                    if (backup is not null)
                    {
                        File.Move(backup, path);
                    }
                }
            }
        }
    }
}
