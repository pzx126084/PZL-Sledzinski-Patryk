using System.Net;
using System.Net.Http.Json;

namespace DemoApp.Integrations.Holidays;

public class HolidayApiClient : IHolidayApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HolidayApiClient> _logger;

    public HolidayApiClient(HttpClient httpClient, ILogger<HolidayApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<HolidayInfo>> GetHolidaysAsync(
        int year,
        string countryCode,
        CancellationToken cancellationToken = default)
    {
        var endpoint = $"api/v3/PublicHolidays/{year}/{countryCode}";
        _logger.LogInformation("Pobieranie świąt dla kraju {CountryCode} na rok {Year}", countryCode, year);

        try
        {
            using var response = await _httpClient.GetAsync(endpoint, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Nie znaleziono danych świąt (404) dla {CountryCode}/{Year}", countryCode, year);
                return Array.Empty<HolidayInfo>();
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                _logger.LogWarning("Przekroczono limit zapytań do API świąt (429)");
                throw new InvalidOperationException("Zewnętrzne API ograniczyło liczbę zapytań (429).");
            }

            if ((int)response.StatusCode >= 500)
            {
                _logger.LogError("Błąd serwera zewnętrznego API: {StatusCode}", (int)response.StatusCode);
                throw new HttpRequestException($"Usługa zewnętrzna niedostępna ({(int)response.StatusCode}).");
            }

            response.EnsureSuccessStatusCode();

            var dtos = await response.Content.ReadFromJsonAsync<List<PublicHolidayDto>>(cancellationToken: cancellationToken)
                       ?? new List<PublicHolidayDto>();

            return dtos.Select(dto => new HolidayInfo
            {
                Date = DateOnly.Parse(dto.Date),
                Name = dto.LocalName,
                IsPublicHoliday = true
            }).ToList();
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Przekroczono czas oczekiwania (timeout) podczas połączenia z API świąt.");
            throw new TimeoutException("Zewnętrzna usługa nie odpowiedziała w wyznaczonym czasie.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Błąd sieciowy podczas komunikacji z API świąt.");
            throw;
        }
    }
}
