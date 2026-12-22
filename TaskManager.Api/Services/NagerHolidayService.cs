using System.Net.Http.Json;

namespace TaskManager.Api.Services;

public record NagerPublicHoliday(DateOnly Date, string LocalName, string Name);

public class NagerHolidayService(HttpClient httpClient, ILogger<NagerHolidayService> logger) : IHolidayService
{
    public bool IsHoliday(DateTime date) => IsHolidayAsync(date).GetAwaiter().GetResult();

    public async Task<bool> IsHolidayAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            var holidays = await httpClient.GetFromJsonAsync<List<NagerPublicHoliday>>(
                $"https://date.nager.at/api/v3/PublicHolidays/{date.Year}/PL",
                cancellationToken);

            var target = DateOnly.FromDateTime(date);
            return holidays?.Any(h => h.Date == target) ?? false;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Nie udało się połączyć z Nager.Date API. Używam lokalnego fallbacku.");
            return date.Month == 12 && date.Day == 25;
        }
    }
}
