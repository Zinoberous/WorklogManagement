using WorklogManagement.Data.Holidays;
using WorklogManagement.Domain.Holidays;

namespace WorklogManagement.Data;

internal sealed partial class WorklogManagementService
{
    public async Task<IEnumerable<Holiday>> GetHolidaysAsync(
        DateOnly from,
        DateOnly to,
        string federalState,
        CancellationToken cancellationToken = default)
    {
        using var client = httpClientFactory.CreateClient();

        List<Holiday> holidays = [];

        for (var year = from.Year; year <= to.Year; year++)
        {
            using var res = await client.GetAsync($"https://date.nager.at/api/v3/PublicHolidays/{year}/DE", cancellationToken);

            res.EnsureSuccessStatusCode();

            var yearHolidays = await res.Content.ReadFromJsonAsync<IEnumerable<HolidaySource>>(cancellationToken: cancellationToken);

            if (yearHolidays != null)
            {
                var relevantHolidays = yearHolidays
                    .Where(h => h.Date >= from && h.Date <= to && (h.Counties == null || h.Counties.Contains(federalState)))
                    .Select(x => new Holiday { Date = x.Date, Name = x.LocalName });

                holidays.AddRange(relevantHolidays);
            }

            holidays.AddRange([
                new() { Date = new(year, 12, 24), Name = "Heiligabend" },
                new() { Date = new(year, 12, 31), Name = "Silvester" },
            ]);
        }

        return holidays;
    }
}
