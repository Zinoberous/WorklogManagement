using Radzen;
using WorklogManagement.Domain.Absences;
using WorklogManagement.Domain.WorkTimes;
using WorklogManagement.UI.Calendar;
using WorklogManagement.UI.Components.Pages.Base;
using WorklogManagement.UI.Services;

namespace WorklogManagement.UI.Components.Pages.CheckIn;

public class CheckInViewModel(IDataService dataService, INavigationService navigationService, IPopupService popupService) : BaseViewModel
{
    private readonly IDataService _dataService = dataService;
    private readonly INavigationService _navigationService = navigationService;
    private readonly IPopupService _popupService = popupService;

    public bool IsOpenNewDialog { get; set => SetValue(ref field, value); } = false;

    public void OpenNewDialog() => IsOpenNewDialog = true;

    public IEnumerable<string> UsedTypes => [
        .. WorkTimes.Select(x => CalendarPresentation.WorkTimeLabels[x.Type]),
        .. Absences.Select(x => CalendarPresentation.AbsenceLabels[x.Type])
    ];

    public bool CreateNewDisabled =>
        CalendarPresentation.WorkTimeLabels.Values
        .Concat(CalendarPresentation.AbsenceLabels.Values)
        .Count() == UsedTypes.Count();

    public DateOnly SelectedDate
    {
        get;
        set
        {
            if (SetValue(ref field, value))
            {
                _ = OnSelectedDateChanged();
            }
        }
    } = DateOnly.FromDateTime(DateTime.Today);

    public async Task OnSelectedDateChanged()
    {
        _navigationService.UpdateQuery("date", $"{SelectedDate:yyyy-MM-dd}");

        await LoadCalendarEntriesAsync();
    }

    public IEnumerable<DateOnly> DatesWithWorkTimes { get; set => SetValue(ref field, value); } = [];

    public IEnumerable<DateOnly> DatesWithAbsences { get; set => SetValue(ref field, value); } = [];

    public bool LoadCalendarEntries { get; set => SetValue(ref field, value); } = true;

    public IEnumerable<WorkTime> WorkTimes { get; set => SetValue(ref field, value.OrderBy(x => x.Type)); } = [];

    public IEnumerable<Absence> Absences { get; set => SetValue(ref field, value.OrderBy(x => x.Type)); } = [];

    public async Task InitAsync(DateOnly? initialDate = null)
    {
        if (initialDate.HasValue)
        {
            SelectedDate = initialDate.Value;
        }

        await Task.WhenAll(
            LoadDatesWithWorkTimesAsync(),
            LoadDatesWithAbsencesAsync(),
            LoadCalendarEntriesAsync());
    }

    public async Task LoadDatesWithWorkTimesAsync()
    {
        try
        {
            DatesWithWorkTimes = await _dataService.GetDatesWithWorkTimesAsync();
        }
        catch
        {
            // hat nur Auswirkungen auf die Darstellung, nicht auf die Funktionalität
        }
    }

    public async Task LoadDatesWithAbsencesAsync()
    {
        try
        {
            DatesWithAbsences = await _dataService.GetDatesWithAbsencesAsync();
        }
        catch
        {
            // hat nur Auswirkungen auf die Darstellung, nicht auf die Funktionalität
        }
    }

    public async Task LoadCalendarEntriesAsync()
    {
        LoadCalendarEntries = true;

        try
        {
            var workTimes = await _dataService.GetWorkTimesAsync(SelectedDate, SelectedDate);
            var absences = await _dataService.GetAbsencesAsync(SelectedDate, SelectedDate);

            // nachträgliche Zuweisung der Werte, so werden die Werte entweder ganz oder gar nicht angezeigt, wenn ein Fehler auftritt
            WorkTimes = workTimes;
            Absences = absences;
        }
        catch
        {
            _popupService.Error("Fehler beim Laden der Kalendareinträge!");
        }
        finally
        {
            LoadCalendarEntries = false;
        }
    }

    public Task<bool> EditWorkTimeAsync(WorkTime workTime, Action<WorkTime> edit)
    {
        var draft = new WorkTime
        {
            Id = workTime.Id,
            Type = workTime.Type,
            Date = workTime.Date,
            Expected = workTime.Expected,
            Actual = workTime.Actual,
            Note = workTime.Note,
        };

        edit(draft);

        return SaveWorkTimeAsync(draft);
    }

    public async Task<bool> SaveWorkTimeAsync(WorkTime workTime)
    {
        WorkTime savedWorkTime;

        try
        {
            savedWorkTime = await _dataService.SaveWorkTimeAsync(workTime);
        }
        catch
        {
            _popupService.Error("Fehler beim Speichern der Anwesenheit!");
            return false;
        }

        // nur wenn neuer Eintrag
        if (savedWorkTime.Id != workTime.Id)
        {
            _popupService.Success($"{CalendarPresentation.WorkTimeLabels[workTime.Type]}-Eintrag wurde gespeichert");
        }

        WorkTimes = [.. WorkTimes.Any(x => x.Id == savedWorkTime.Id)
            ? WorkTimes.Select(x => x.Id == savedWorkTime.Id ? savedWorkTime : x)
            : WorkTimes.Append(savedWorkTime)];

        DatesWithWorkTimes = [.. DatesWithWorkTimes.Append(savedWorkTime.Date).Distinct()];

        return true;
    }

    public async Task<bool> DeleteWorkTimeAsync(WorkTime workTime)
    {
        if (!(await _popupService.Confirm("Eintrag löschen", "Möchtest du den Eintrag wirklich löschen?")))
        {
            return false;
        }

        try
        {
            await _dataService.DeleteWorkTimeAsync(workTime.Id);
        }
        catch
        {
            _popupService.Error("Fehler beim Löschen der Anwesenheit!");
            return false;
        }

        WorkTimes = [.. WorkTimes.Where(x => x.Id != workTime.Id)];

        if (!WorkTimes.Any())
        {
            DatesWithWorkTimes = [.. DatesWithWorkTimes.Where(x => x != SelectedDate)];
        }

        _popupService.Info($"{CalendarPresentation.WorkTimeLabels[workTime.Type]}-Eintrag wurde gelöscht!");

        return true;
    }

    public Task<bool> EditAbsenceAsync(Absence absence, Action<Absence> edit)
    {
        var draft = new Absence
        {
            Id = absence.Id,
            Type = absence.Type,
            Date = absence.Date,
            Duration = absence.Duration,
            Note = absence.Note,
        };

        edit(draft);

        return SaveAbsenceAsync(draft);
    }

    public async Task<bool> SaveAbsenceAsync(Absence absence)
    {
        Absence savedAbsence;

        try
        {
            savedAbsence = await _dataService.SaveAbsenceAsync(absence);
        }
        catch
        {
            _popupService.Error("Fehler beim Speichern der Abwesenheit!");
            return false;
        }

        // nur wenn neuer Eintrag
        if (savedAbsence.Id != absence.Id)
        {
            _popupService.Success($"{CalendarPresentation.AbsenceLabels[absence.Type]}-Eintrag wurde gespeichert");
        }

        Absences = [.. Absences.Any(x => x.Id == savedAbsence.Id)
            ? Absences.Select(x => x.Id == savedAbsence.Id ? savedAbsence : x)
            : Absences.Append(savedAbsence)];

        DatesWithAbsences = [.. DatesWithAbsences.Append(savedAbsence.Date).Distinct()];

        return true;
    }

    public async Task<bool> DeleteAbsenceAsync(Absence absence)
    {
        if (!(await _popupService.Confirm("Eintrag löschen", "Möchtest du den Eintrag wirklich löschen?")))
        {
            return false;
        }

        try
        {
            await _dataService.DeleteAbsenceAsync(absence.Id);
        }
        catch
        {
            _popupService.Error("Fehler beim Löschen der Abwesenheit!");
            return false;
        }

        Absences = [.. Absences.Where(x => x.Id != absence.Id)];

        if (!Absences.Any())
        {
            DatesWithAbsences = [.. DatesWithAbsences.Where(x => x != SelectedDate)];
        }

        _popupService.Info($"{CalendarPresentation.AbsenceLabels[absence.Type]}-Eintrag wurde gelöscht!");

        return true;
    }
}
