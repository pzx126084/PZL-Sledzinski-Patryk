using System.Net;
using DemoApp.Integrations.Holidays;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DemoApp.Tests;

public class HolidayApiClientTests
{
    private class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;
        public FakeHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) => _handler = handler;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => _handler(request, cancellationToken);
    }

    [Fact]
    public async Task GetHolidaysAsync_When404_ReturnsEmptyList()
    {
        var handler = new FakeHttpMessageHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)));
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://test.local/") };
        var client = new HolidayApiClient(httpClient, NullLogger<HolidayApiClient>.Instance);

        var result = await client.GetHolidaysAsync(2026, "XX");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetHolidaysAsync_When429_ThrowsInvalidOperationException()
    {
        var handler = new FakeHttpMessageHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)));
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://test.local/") };
        var client = new HolidayApiClient(httpClient, NullLogger<HolidayApiClient>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetHolidaysAsync(2026, "PL"));
    }

    [Fact]
    public async Task GetHolidaysAsync_When503_ThrowsHttpRequestException()
    {
        var handler = new FakeHttpMessageHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://test.local/") };
        var client = new HolidayApiClient(httpClient, NullLogger<HolidayApiClient>.Instance);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetHolidaysAsync(2026, "PL"));
    }

    [Fact]
    public async Task GetHolidaysAsync_WhenTimeout_ThrowsTimeoutException()
    {
        var handler = new FakeHttpMessageHandler(async (_, ct) =>
        {
            await Task.Delay(500, ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://test.local/"), Timeout = TimeSpan.FromMilliseconds(50) };
        var client = new HolidayApiClient(httpClient, NullLogger<HolidayApiClient>.Instance);

        await Assert.ThrowsAsync<TimeoutException>(() => client.GetHolidaysAsync(2026, "PL"));
    }
}
