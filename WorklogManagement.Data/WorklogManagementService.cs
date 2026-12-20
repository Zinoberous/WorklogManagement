using Microsoft.EntityFrameworkCore;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Absences;
using WorklogManagement.Domain.Holidays;
using WorklogManagement.Domain.Statistics;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.Worklogs;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService(
    IDbContextFactory<WorklogManagementDbContext> dbContextFactory,
    IHttpClientFactory httpClientFactory,
    string attachmentsBaseDir)
    : IWorklogManagementService;

public interface IWorklogManagementService
{
    Task<IEnumerable<Holiday>> GetHolidaysAsync(
        DateOnly from,
        DateOnly to,
        string federalState,
        CancellationToken cancellationToken = default);

    Task<List<AbsenceTypeLookup>> GetAbsenceTypesAsync(CancellationToken cancellationToken = default);

    Task<Absence> GetAbsenceByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<Absence>> GetAbsencesAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<List<DateOnly>> GetDatesWithAbsencesAsync(CancellationToken cancellationToken = default);

    Task<Absence> SaveAbsenceAsync(Absence absence, CancellationToken cancellationToken = default);

    Task DeleteAbsenceAsync(int id, CancellationToken cancellationToken = default);

    Task<List<WorkTimeTypeLookup>> GetWorkTimeTypesAsync(CancellationToken cancellationToken = default);

    Task<WorkTime> GetWorkTimeByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<WorkTime>> GetWorkTimesAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<List<DateOnly>> GetDatesWithWorkTimesAsync(CancellationToken cancellationToken = default);

    Task<WorkTime> SaveWorkTimeAsync(WorkTime workTime, CancellationToken cancellationToken = default);

    Task DeleteWorkTimeAsync(int id, CancellationToken cancellationToken = default);

    Task<List<TicketStatusLookup>> GetTicketStatusesAsync(CancellationToken cancellationToken = default);

    Task<Ticket> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<Ticket>> GetTicketsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<Ticket> SaveTicketAsync(TicketUpsertRequest item, CancellationToken cancellationToken = default);

    Task DeleteTicketAsync(int id, CancellationToken cancellationToken = default);

    Task<TicketAttachment> GetTicketAttachmentByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<TicketAttachment>> GetTicketAttachmentsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<TicketAttachment> SaveTicketAttachmentAsync(TicketAttachment item, CancellationToken cancellationToken = default);

    Task DeleteTicketAttachmentAsync(int id, CancellationToken cancellationToken = default);

    Task<TicketStatusLog> GetTicketStatusLogByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<TicketStatusLog>> GetTicketStatusLogsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<TicketStatusLog> SaveTicketStatusLogAsync(TicketStatusLog item, CancellationToken cancellationToken = default);

    Task<Worklog> GetWorklogByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<Worklog>> GetWorklogsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<Worklog> SaveWorklogAsync(WorklogUpsertRequest item, CancellationToken cancellationToken = default);

    Task DeleteWorklogAsync(int id, CancellationToken cancellationToken = default);

    Task<WorklogAttachment> GetWorklogAttachmentByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Page<WorklogAttachment>> GetWorklogAttachmentsAsync(
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default);

    Task<WorklogAttachment> SaveWorklogAttachmentAsync(WorklogAttachment item, CancellationToken cancellationToken = default);

    Task DeleteWorklogAttachmentAsync(int id, CancellationToken cancellationToken = default);

    Task<OvertimeInfo> GetOvertime(CancellationToken cancellationToken = default);

    Task<Dictionary<CalendarEntryType, int>> GetCalendarStatistics(int? year = null, CancellationToken cancellationToken = default);

    Task<Dictionary<TicketStatus, int>> GetTicketStatistics(CancellationToken cancellationToken = default);
}
