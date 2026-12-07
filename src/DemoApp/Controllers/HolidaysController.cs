using DemoApp.Integrations.Holidays;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

/// <summary>
/// Kontroler udostępniający informacje o dniach ustawowo wolnych od pracy.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HolidaysController : ControllerBase
{
    private readonly IHolidayApiClient _holidayClient;

    public HolidaysController(IHolidayApiClient holidayClient)
    {
        _holidayClient = holidayClient;
    }

    /// <summary>
    /// Pobiera listę świąt dla wskazanego roku i kodu kraju.
    /// </summary>
    [HttpGet("{year}/{countryCode}")]
    public async Task<IActionResult> Get(int year, string countryCode, CancellationToken cancellationToken)
    {
        try
        {
            var holidays = await _holidayClient.GetHolidaysAsync(year, countryCode, cancellationToken);
            return Ok(holidays);
        }
        catch (TimeoutException ex)
        {
            return StatusCode(504, new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(429, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
    }
}
