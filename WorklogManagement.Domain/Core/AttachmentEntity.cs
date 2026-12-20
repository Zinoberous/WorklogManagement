namespace WorklogManagement.Domain.Core;

public abstract class AttachmentEntity : Entity
{
    public required string Name { get; set; }

    public string? Comment { get; set; }

    // wird via DataService aus Dateisystem geladen und beim Speichern wieder zurückgeschrieben
    public string Data { get; set; } = null!;
}
