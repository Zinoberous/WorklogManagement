namespace WorklogManagement.API;

internal static class Configuration
{
    internal static string AttachmentsBaseDir { get; private set; } = Path.Combine(".", "Attachments");

    internal static void SetAttachmentsBaseDir(string attachmentsBaseDir)
    {
        AttachmentsBaseDir = attachmentsBaseDir;
    }
}
