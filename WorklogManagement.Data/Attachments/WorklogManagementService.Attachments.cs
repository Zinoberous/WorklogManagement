using WorklogManagement.Domain.Core;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    private const string AttachmentsTicketsDirectory = "Tickets";
    private const string AttachmentsWorklogsDirectory = "Worklogs";

    private string GetAttachmentsDirectory(Ticket ticket)
        => GetAttachmentsDirectory(AttachmentsTicketsDirectory, ticket.Id);

    private string GetAttachmentsDirectory(TicketAttachment attachment)
        => GetAttachmentsDirectory(AttachmentsTicketsDirectory, attachment.TicketId);

    private string GetAttachmentsDirectory(Worklog worklog)
        => GetAttachmentsDirectory(AttachmentsWorklogsDirectory, worklog.Id);

    private string GetAttachmentsDirectory(WorklogAttachment attachment)
        => GetAttachmentsDirectory(AttachmentsWorklogsDirectory, attachment.WorklogId);

    private string GetAttachmentsDirectory(string subDir, int id)
        => Path.Combine(attachmentsBaseDir, subDir, $"{id}");

    private string GetAttachmentPath(TicketAttachment attachment)
        => GetAttachmentPath(GetAttachmentsDirectory(attachment), attachment.Name);

    private string GetAttachmentPath(WorklogAttachment attachment)
        => GetAttachmentPath(GetAttachmentsDirectory(attachment), attachment.Name);

    private static string GetAttachmentPath(string directory, string name)
    {
        if (string.IsNullOrWhiteSpace(name)
            || name is "." or ".."
            || name.IndexOfAny(['/', '\\']) >= 0
            || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Ungültiger Dateiname.", nameof(name));
        }

        return Path.Combine(directory, name);
    }

    private Task LoadAttachmentAsync(TicketAttachment attachment, CancellationToken cancellationToken)
        => LoadAttachmentAsync(attachment, GetAttachmentPath(attachment), cancellationToken);

    private Task LoadAttachmentAsync(WorklogAttachment attachment, CancellationToken cancellationToken)
        => LoadAttachmentAsync(attachment, GetAttachmentPath(attachment), cancellationToken);

    private static async Task LoadAttachmentAsync(AttachmentEntity attachment, string filePath, CancellationToken cancellationToken)
    {
        var bytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        attachment.Data = Convert.ToBase64String(bytes);
    }

    private Task SaveAttachmentAsync(TicketAttachment attachment, CancellationToken cancellationToken)
        => SaveAttachmentAsync(attachment, GetAttachmentPath(attachment), cancellationToken);

    private Task SaveAttachmentAsync(WorklogAttachment attachment, CancellationToken cancellationToken)
        => SaveAttachmentAsync(attachment, GetAttachmentPath(attachment), cancellationToken);

    private static async Task SaveAttachmentAsync(AttachmentEntity attachment, string filePath, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(filePath)!;
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var bytes = Convert.FromBase64String(attachment.Data);
        var stream = File.Open(filePath, FileMode.CreateNew, FileAccess.Write);

        try
        {
            await using (stream)
            {
                await stream.WriteAsync(bytes, cancellationToken);
            }
        }
        catch
        {
            File.Delete(filePath);
            throw;
        }
    }
}
