namespace WorklogManagement.Data.Attachments;

internal sealed class AttachmentFileBackup
{
    internal string SourcePath { get; init; }
    internal string? BackupPath { get; init; }

    private AttachmentFileBackup(string sourcePath, string? backupPath)
    {
        SourcePath = sourcePath;
        BackupPath = backupPath;
    }

    internal static AttachmentFileBackup Create(string sourcePath)
    {
        string? backupPath = null;

        if (File.Exists(sourcePath))
        {
            backupPath = Path.Combine(Path.GetDirectoryName(sourcePath)!, $"{Path.GetFileNameWithoutExtension(sourcePath)}_Backup_{DateTime.UtcNow:yyyyMMddHHmmss}{Path.GetExtension(sourcePath)}");
            File.Copy(sourcePath, backupPath);
        }

        return new(sourcePath, backupPath);
    }

    internal void Rollback()
    {
        if (BackupPath is null)
        {
            Delete(SourcePath);
        }
        else if (File.Exists(BackupPath))
        {
            Delete(SourcePath);
            File.Move(BackupPath, SourcePath);
        }
    }

    internal void Delete()
    {
        Delete(BackupPath);
    }

    private static void Delete(string? path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
