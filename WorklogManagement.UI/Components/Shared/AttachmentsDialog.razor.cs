using Microsoft.AspNetCore.Components;
using WorklogManagement.Domain.Core;

namespace WorklogManagement.UI.Components.Shared;

public partial class AttachmentsDialog<TAttachment> where TAttachment : AttachmentEntity
{
    [Parameter]
    public bool IsOpen { get; set; }

    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    [Parameter]
    public IEnumerable<TAttachment> Attachments { get; set; } = [];

    [Parameter]
    public EventCallback<IEnumerable<TAttachment>> AttachmentsChanged { get; set; }

    [Parameter, EditorRequired]
    public required Func<string, string, TAttachment> CreateAttachment { get; set; }

    [Parameter]
    public string Title { get; set; } = string.Empty;
}
