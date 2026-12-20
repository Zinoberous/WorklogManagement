namespace WorklogManagement.Domain.Core;

public abstract class AttachmentEntity : EntityBase
{
    protected AttachmentEntity(int id) : base(id) { }

    protected AttachmentEntity() { }

    public required string Name { get; set; }

    public string? Comment { get; set; }

    // wird via DataService aus Dateisystem geladen und beim Speichern wieder zurückgeschrieben
    public string Data { get; set; } = null!;
}
