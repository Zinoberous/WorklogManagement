using Microsoft.AspNetCore.Components;
using Radzen;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.UI.Services;
using WorklogManagement.UI.Tickets;

namespace WorklogManagement.UI.Components.Shared;

public partial class TicketStatusDropDown
{
    [Parameter]
    public TicketStatus Value { get; set; } = TicketStatus.Todo;

    [Parameter]
    public EventCallback<TicketStatus> ValueChanged { get; set; }

    [Inject]
    private ITicketStatusService TicketStatusService { get; set; } = null!;

    private IDictionary<TicketStatus, string> TicketStatusChangeOptions
        => TicketStatusService.GetNextStatusOptions(Value).ToDictionary(x => x, x => TicketPresentation.TicketStatusLabels[x]);

    private string StatusStyle => $"color: {TicketPresentation.TicketStatusColor[Value]}; background-color: {TicketPresentation.TicketStatusBgColor[Value]}";

    private void StatusRender(DropDownItemRenderEventArgs<TicketStatus> args)
    {
        if (args.Item is KeyValuePair<TicketStatus, string> item)
        {
            var status = item.Key;

            if (status == Value)
            {
                args.Attributes.Add("style", "display: none;");
            }
            else
            {
                args.Attributes.Add("style", $"color: {TicketPresentation.TicketStatusColor[status]}; background-color: {TicketPresentation.TicketStatusBgColor[status]};");
            }
        }
    }
}
