using WorklogManagement.Data;
using WorklogManagement.Domain.Holidays;

namespace WorklogManagement.API.Holidays;

internal static class HolidayEndpoints
{
    internal static IEndpointRouteBuilder RegisterHolidayEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/holidays").WithTags("Holidays");

        group.MapGet("/{federalState}", GetAsync);

        return app;
    }

    private static Task<IEnumerable<Holiday>> GetAsync(
        IWorklogManagementService service,
        string federalState,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
        => service.GetHolidaysAsync(from, to, federalState, cancellationToken);
}
