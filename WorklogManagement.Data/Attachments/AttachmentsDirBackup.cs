namespace WorklogManagement.Data.Attachments;

internal sealed class AttachmentsDirBackup
{
    internal string SourceDir { get; init; }
    internal string? BackupDir { get; init; }

    private AttachmentsDirBackup(string sourceDir, string? backupDir)
    {
        SourceDir = sourceDir;
        BackupDir = backupDir;
    }

    internal static AttachmentsDirBackup Create(string sourceDir)
    {
        string? backupDir = null;

        if (Directory.Exists(sourceDir))
        {
            backupDir = Path.Combine(Path.GetDirectoryName(sourceDir)!, $"{Path.GetFileName(sourceDir)}_Backup_{DateTime.UtcNow:yyyyMMddHHmmss}");
            CopyDirectory(sourceDir, backupDir);
        }

        return new(sourceDir, backupDir);
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);

        foreach (var file in Directory.EnumerateFiles(source))
        {
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)));
        }

        foreach (var directory in Directory.EnumerateDirectories(source))
        {
            CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
        }
    }

    internal void Rollback()
    {
        if (BackupDir is null)
        {
            Delete(SourceDir);
        }
        else if (Directory.Exists(BackupDir))
        {
            Delete(SourceDir);
            Directory.Move(BackupDir, SourceDir);
        }
    }

    internal void Delete()
    {
        Delete(BackupDir);
    }

    private static void Delete(string? directory)
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
