using WorklogManagement.Shared;
using WorklogManagement.UI.Components.Pages.Base;
using WorklogManagement.UI.Services;
using WorklogManagement.Data.Tickets;
using Ticket = WorklogManagement.UI.Tickets.Ticket;
using TicketAttachment = WorklogManagement.UI.Tickets.TicketAttachment;
using TicketStatusLog = WorklogManagement.UI.Tickets.TicketStatusLog;

namespace WorklogManagement.UI.Components.Pages.TicketForm;

public class TicketFormViewModel(IDataService dataService, INavigationService navigationService, IPopupService popupService) : BaseViewModel
{
    private readonly IDataService _dataService = dataService;
    private readonly INavigationService _navigationService = navigationService;
    private readonly IPopupService _popupService = popupService;

    private Ticket _ticket = null!;

    public bool IsLoading { get; set => SetValue(ref field, value); } = true;

    public string Title
    {
        get => _ticket.Title;
        set => _ = SaveTicketAsync(_ticket with { Title = value });
    }

    public IEnumerable<TicketAttachment> Attachments => _ticket.Attachments;
    public async Task AttachmentsChanged(IEnumerable<Attachment> attachments)
    {
        await SaveTicketAsync(_ticket with
        {
            Attachments = [
                .. attachments.Select(x => new TicketAttachment
                {
                    Id = x.Id,
                    Name = x.Name,
                    Comment = x.Comment,
                    Data = x.Data,
                })
            ]
        });
    }

    public bool IsOpenAttachmentsDialog { get; set => SetValue(ref field, value); } = false;

    public void OpenAttachmentsDialog() => IsOpenAttachmentsDialog = true;

    public TicketStatus Status
    {
        get => _ticket.Status;
        set => _ = SaveTicketAsync(_ticket with { Status = value, StatusNote = null });
    }

    public string? StatusNote
    {
        get => _ticket.StatusNote;
        set => _ = SaveTicketAsync(_ticket with { StatusNote = value });
    }

    public bool IsOpenStatusNoteDialog { get; set => SetValue(ref field, value); } = false;

    public void OpenStatusNoteDialog() => IsOpenStatusNoteDialog = true;

    public bool LoadStatusLogs { get; set => SetValue(ref field, value); } = false;

    public IEnumerable<TicketStatusLog> StatusLogs
    {
        get => field.OrderByDescending(x => x.StartedAt).ThenByDescending(x => x.Id);
        set => SetValue(ref field, value);
    } = [];

    public bool IsOpenStatusLogsDialog { get; set => SetValue(ref field, value); } = false;

    public async Task OpenStatusLogsDialog()
    {
        IsOpenStatusLogsDialog = true;
        await LoadStatusLogsAsync(_ticket.Id);
    }

    public TimeSpan TimeSpent => TimeSpan.FromTicks(Worklogs.Sum(x => x.TimeSpent.Ticks));

    public IEnumerable<Worklog> Worklogs
    {
        get => field.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id);
        set => SetValue(ref field, value);
    } = [];

    public bool IsOpenWorklogsDialog { get; set => SetValue(ref field, value); } = false;

    public void OpenWorklogsDialog() => IsOpenWorklogsDialog = true;

    public IEnumerable<Ticket> SubTickets
    {
        get;
        set => SetValue(ref field, value);
    } = [];

    public bool IsOpenSubTicketsDialog { get; set => SetValue(ref field, value); } = false;

    public void OpenSubTicketsDialog() => IsOpenSubTicketsDialog = true;

    public Ticket? Ref
    {
        get => _ticket.Ref is not null ? new Ticket { Id = _ticket.Ref.Id, Title = _ticket.Ref.Title, Status = _ticket.Ref.Status } : null;
        set => _ = SaveTicketAsync(_ticket with { Ref = value is not null ? new RefTicket { Id = value.Id, Title = value.Title, Status = value.Status } : null });
    }

    public string? Description
    {
        get => _ticket.Description;
        set => _ = SaveTicketAsync(_ticket with { Description = value });
    }

    public async Task LoadAsync(int ticketId)
    {
        IsLoading = true;

        IsOpenAttachmentsDialog = false;
        IsOpenStatusNoteDialog = false;
        IsOpenStatusLogsDialog = false;
        IsOpenWorklogsDialog = false;
        IsOpenSubTicketsDialog = false;

        try
        {
            await Task.WhenAll(
                LoadTicketAsync(ticketId),
                LoadWorklogsAsync(ticketId),
                LoadSubTicketsAsync(ticketId));
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadTicketAsync(int id)
    {
        _ticket = await _dataService.GetTicketAsync(id);
    }

    private async Task LoadWorklogsAsync(int ticketId)
    {
        Worklogs = [.. (await _dataService.GetWorklogsAsync(0, 0, $"TicketId == {ticketId}")).Items];
    }

    private async Task LoadSubTicketsAsync(int ticketId)
    {
        SubTickets = [.. (await _dataService.GetTicketsAsync(0, 0, $"RefId == {ticketId}")).Items];
    }

    private async Task LoadStatusLogsAsync(int ticketId)
    {
        LoadStatusLogs = true;

        try
        {
            StatusLogs = await _dataService.GetTicketStatusLogsAsync(ticketId);
        }
        catch
        {
            _popupService.Error("Fehler beim Laden vom Statusverlauf!");
        }
        finally
        {
            LoadStatusLogs = false;
        }
    }

    private async Task SaveTicketAsync(Ticket ticket)
    {
        _ticket = ticket;

        await _dataService.SaveTicketAsync(ticket);
    }

    public async Task<bool> SaveStatusLogAsync(TicketStatusLog statusLog)
    {
        TicketStatusLog savedStatusLog;

        try
        {
            savedStatusLog = await _dataService.SaveTicketStatusLogAsync(statusLog);
        }
        catch
        {
            _popupService.Error("Fehler beim Speichern vom Statuskommentar!");
            return false;
        }

        if (StatusLogs.FirstOrDefault()?.Id == savedStatusLog.Id)
        {
            _ticket.StatusNote = savedStatusLog.Note;
            OnPropertyChanged(nameof(StatusNote));
        }

        StatusLogs = [.. StatusLogs.Where(x => x.Id != statusLog.Id).Append(savedStatusLog)];

        return true;
    }

    public async Task<bool> DeleteTicketAsync()
    {
        if (!(await _popupService.Confirm("Ticket löschen", "Möchtest du das Ticket wirklich löschen?")))
        {
            return false;
        }

        try
        {
            await _dataService.DeleteTicketAsync(_ticket.Id);
        }
        catch
        {
            _popupService.Error("Fehler beim Löschen!");
            return false;
        }

        _popupService.Info("Ticket gelöscht!");
        _navigationService.NavigateToPage("ticket-list");

        return true;
    }

    public async Task<bool> SaveWorklogAsync(Worklog? worklog = null)
    {
        worklog ??= new Worklog
        {
            Date = DateOnly.FromDateTime(DateTimeOffset.Now.Date),
            Ticket = new()
            {
                Id = _ticket.Id,
                Title = _ticket.Title,
                Status = _ticket.Status,
            },
            TimeSpent = TimeSpan.Zero,
        };

        Worklog savedWorklog;

        try
        {
            savedWorklog = await _dataService.SaveWorklogAsync(worklog);
        }
        catch
        {
            _popupService.Error("Fehler beim Speichern vom Arbeitsaufwand!");
            return false;
        }

        Worklogs = [.. Worklogs.Where(x => x.Id != worklog.Id).Append(savedWorklog)];

        return true;
    }

    public async Task<bool> DeleteWorklogAsync(Worklog worklog)
    {
        if (!(await _popupService.Confirm("Arbeitsaufwand löschen", "Möchtest du den Arbeitsaufwand wirklich löschen?")))
        {
            return false;
        }

        Worklogs = [.. Worklogs.Where(x => x.Id != worklog.Id)];

        try
        {
            await _dataService.DeleteWorklogAsync(worklog.Id);
        }
        catch
        {
            _popupService.Error("Fehler beim Löschen vom Arbeitsaufwand!");
            return false;
        }

        return true;
    }
}
