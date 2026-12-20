using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using System.Reflection.Metadata;
using WorklogManagement.Domain.Core;
using WorklogManagement.UI.Services;

namespace WorklogManagement.UI.Components.Shared;

public partial class AttachmentPanel<TAttachment> where TAttachment : AttachmentEntity
{
    [Parameter]
    public IEnumerable<TAttachment> Attachments { get; set; } = [];

    [Parameter]
    public EventCallback<IEnumerable<TAttachment>> AttachmentsChanged { get; set; }

    [Parameter, EditorRequired]
    public required Func<string, string, TAttachment> CreateAttachment { get; set; }

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = null!;

    [Inject]
    private IPopupService PopupService { get; set; } = null!;

    private async Task Add(UploadChangeEventArgs args)
    {
        ICollection<TAttachment> attachments = [.. Attachments];

        foreach (var file in args.Files!)
        {
            await using var stream = file.OpenReadStream();

            await using MemoryStream memoryStream = new();
            await stream.CopyToAsync(memoryStream);

            attachments.Add(CreateAttachment(file.Name, Convert.ToBase64String(memoryStream.ToArray())));
        }

        Attachments = attachments;
        await AttachmentsChanged.InvokeAsync(Attachments);
    }

    private async Task Edit(TAttachment attachment, string? comment)
    {
        attachment.Comment = comment;
        await AttachmentsChanged.InvokeAsync(Attachments);
    }

    private async Task Remove(TAttachment attachment)
    {
        if (!(await PopupService.Confirm("Anhang löschen", "Möchtest du den Anhang wirklich löschen?")))
        {
            return;
        }

        Attachments = [.. Attachments.Where(a => a.Name != attachment.Name)];
        await AttachmentsChanged.InvokeAsync(Attachments);
    }

    private async Task Download(TAttachment attachment)
    {
        await JSRuntime.InvokeVoidAsync("downloadFile", attachment.Name, attachment.Data);
    }
}
