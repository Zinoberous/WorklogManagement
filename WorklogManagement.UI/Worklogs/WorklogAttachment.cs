namespace WorklogManagement.UI.Worklogs;

public record WorklogAttachment : Attachment
{
    public required int WorklogId { get; set; }
}
