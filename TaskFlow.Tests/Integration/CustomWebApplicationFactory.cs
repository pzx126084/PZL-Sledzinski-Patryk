using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TaskManager.Api.Services;

namespace TaskFlow.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var holidayMock = new Mock<IHolidayService>();
            holidayMock.Setup(h => h.IsHoliday(It.IsAny<DateTime>())).Returns(false);
            services.AddSingleton(holidayMock.Object);
        });
    }
}
