using WorklogManagement.Data.Core;

namespace WorklogManagement.Data.Worklogs;

public class WorklogAttachment : AttachmentEntity
{
    public required int WorklogId { get; set; }
}
