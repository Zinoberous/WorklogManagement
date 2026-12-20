using WorklogManagement.Data;
using WorklogManagement.Domain.Statistics;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.API.Statistics;

internal static class StatisticEndpoints
{
    internal static IEndpointRouteBuilder RegisterStatisticEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/statistics").WithTags("Statistics");

        group.MapGet("/overtime", GetOvertime);
        group.MapGet("/calendar", GetCalendarStatics);
        group.MapGet("/tickets", GetTicketStatistics);

        return app;
    }

    private static Task<OvertimeInfo> GetOvertime(
        IWorklogManagementService service,
        CancellationToken cancellationToken = default)
        => service.GetOvertime(cancellationToken);

    private static Task<Dictionary<CalendarEntryType, int>> GetCalendarStatics(
        IWorklogManagementService service,
        int? year = null,
        CancellationToken cancellationToken = default)
        => service.GetCalendarStatistics(year, cancellationToken);

    private static Task<Dictionary<TicketStatus, int>> GetTicketStatistics(
        IWorklogManagementService service,
        CancellationToken cancellationToken = default)
        => service.GetTicketStatistics(cancellationToken);
}
