using Microsoft.AspNetCore.Components;
using Radzen;
using System.Reflection.Metadata;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.UI.Services;
using WorklogManagement.UI.Tickets;

namespace WorklogManagement.UI.Components.Shared;

public partial class TicketSearch
{
    [Parameter]
    public RefTicket? Value { get; set; }

    [Parameter]
    public EventCallback<RefTicket?> ValueChanged { get; set; }

    [Parameter]
    public string Placeholder { get; set; } = string.Empty;

    [Parameter]
    public bool AllowClear { get; set; }

    [Inject]
    private IDataService DataService { get; set; } = null!;

    private IEnumerable<RefTicket> Tickets { get; set; } = [];

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            await Search(null);
        }
    }

    private Task SelectTicketAsync(int? id)
        => ValueChanged.InvokeAsync(id is null ? null : Tickets.FirstOrDefault(ticket => ticket.Id == id));

    private async Task LoadData(LoadDataArgs args) => await Search(args.Filter);
    private async Task Search(string? searchText)
    {
        var searchResult = string.IsNullOrWhiteSpace(searchText)
            ? await DataService.GetTicketsAsync(0, 0, $"id == 1 or status == {(int)TicketStatus.Running}")
            : await DataService.GetTicketsAsync(0, 0, $@"Title.Contains(""{searchText}"")");

        Tickets = [.. searchResult.Items
            .OrderBy(x => TicketPresentation.TicketStatusDone.Contains(x.Status) ? 1 : 0)
            .ThenBy(x => x.Id)
            .Select(ticket => new RefTicket { Id = ticket.Id, Title = ticket.Title, Status = ticket.Status })];

        await InvokeAsync(StateHasChanged);
    }
}
