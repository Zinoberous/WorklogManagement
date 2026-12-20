using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Worklogs;

public class WorklogAttachment : AttachmentEntity
{
    public int WorklogId { get; set; }
}
