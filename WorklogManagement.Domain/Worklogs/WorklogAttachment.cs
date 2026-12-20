using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Worklogs;

public class WorklogAttachment : AttachmentEntity
{
    public required int WorklogId { get; set; }
}
