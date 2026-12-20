using WorklogManagement.Data;
using WorklogManagement.Domain;
using WorklogManagement.Domain.Absences;

namespace WorklogManagement.API.Absences;

internal static class AbsenceEndpoints
{
    internal static IEndpointRouteBuilder RegisterAbsenceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/absences").WithTags("Absences");

        group.MapGet("", GetAbsencesAsync);
        group.MapGet("/types", GetAbsenceTypesAsync);
        group.MapGet("/{id}", GetAbsenceByIdAsync);
        group.MapGet("/dates", GetDatesWithAbsencesAsync);
        group.MapPost("", SaveAbsenceAsync);
        group.MapDelete("/{id}", DeleteAbsenceAsync);

        return app;
    }

    private static Task<List<AbsenceTypeLookup>> GetAbsenceTypesAsync(
        IWorklogManagementService service,
        CancellationToken cancellationToken)
        => service.GetAbsenceTypesAsync(cancellationToken);

    private static Task<Page<Absence>> GetAbsencesAsync(
        IWorklogManagementService service,
        string sortBy = "Id",
        int pageSize = 0,
        int pageIndex = 0,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => service.GetAbsencesAsync(sortBy, pageSize, pageIndex, filter, cancellationToken);

    private static Task<Absence> GetAbsenceByIdAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken = default)
        => service.GetAbsenceByIdAsync(id, cancellationToken);

    private static Task<List<DateOnly>> GetDatesWithAbsencesAsync(
        IWorklogManagementService service,
        CancellationToken cancellationToken = default)
        => service.GetDatesWithAbsencesAsync(cancellationToken);

    private static Task<Absence> SaveAbsenceAsync(
        IWorklogManagementService service,
        Absence absence,
        CancellationToken cancellationToken = default)
        => service.SaveAbsenceAsync(absence, cancellationToken);

    private static Task DeleteAbsenceAsync(
        IWorklogManagementService service,
        int id,
        CancellationToken cancellationToken = default)
        => service.DeleteAbsenceAsync(id, cancellationToken);
}
