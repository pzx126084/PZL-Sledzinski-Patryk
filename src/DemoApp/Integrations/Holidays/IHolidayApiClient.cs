namespace DemoApp.Integrations.Holidays;

public interface IHolidayApiClient
{
    Task<IReadOnlyList<HolidayInfo>> GetHolidaysAsync(int year, string countryCode, CancellationToken cancellationToken = default);
}
