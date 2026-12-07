namespace DemoApp.Integrations.Holidays;

public class HolidayInfo
{
    public DateOnly Date { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsPublicHoliday { get; set; }
}
