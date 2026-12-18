namespace WorklogManagement.Data.Core;

public abstract class AttachmentEntity : EntityBase
{
    protected AttachmentEntity(int id) : base(id) { }

    protected AttachmentEntity() { }

    public required string Name { get; set; }

    public string? Data { get; set; }

    public string? Comment { get; set; }
}
