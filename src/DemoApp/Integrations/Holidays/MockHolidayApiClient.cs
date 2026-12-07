namespace DemoApp.Integrations.Holidays;

public class MockHolidayApiClient : IHolidayApiClient
{
    public Task<IReadOnlyList<HolidayInfo>> GetHolidaysAsync(
        int year,
        string countryCode,
        CancellationToken cancellationToken = default)
    {
        if (countryCode.Equals("ERR", StringComparison.OrdinalIgnoreCase))
        {
            throw new HttpRequestException("Symulacja awarii usługi zewnętrznej (503).");
        }

        IReadOnlyList<HolidayInfo> mockData = new List<HolidayInfo>
        {
            new() { Date = new DateOnly(year, 1, 1), Name = "Nowy Rok (Mock)", IsPublicHoliday = true },
            new() { Date = new DateOnly(year, 5, 3), Name = "Święto Konstytucji 3 Maja (Mock)", IsPublicHoliday = true }
        };

        return Task.FromResult(mockData);
    }
}
