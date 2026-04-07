using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Xunit;
using YukiWeb.Middleware;

namespace YukiWeb.Tests;

public class VisitorLoggingMiddlewareTests
{
    // --- IsPageRequest ---

    [Theory]
    [InlineData("/")]
    [InlineData("/about")]
    [InlineData("")]
    public void IsPageRequest_ReturnsTrue_ForPagePaths(string path) =>
        Assert.True(VisitorLoggingMiddleware.IsPageRequest(path));

    [Theory]
    [InlineData("/css/main.css")]
    [InlineData("/js/app.js")]
    [InlineData("/assets/cv/file.pdf")]
    [InlineData("/favicon.ico")]
    public void IsPageRequest_ReturnsFalse_ForStaticAssets(string path) =>
        Assert.False(VisitorLoggingMiddleware.IsPageRequest(path));

    // --- ExtractIp ---

    [Fact]
    public void ExtractIp_ReturnsFirstXForwardedForIp()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Forwarded-For"] = "1.2.3.4, 5.6.7.8";
        Assert.Equal("1.2.3.4", VisitorLoggingMiddleware.ExtractIp(context));
    }

    [Fact]
    public void ExtractIp_FallsBackToRemoteIpAddress()
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse("9.10.11.12");
        Assert.Equal("9.10.11.12", VisitorLoggingMiddleware.ExtractIp(context));
    }

    [Fact]
    public void ExtractIp_ReturnsUnknown_WhenNoIpAvailable()
    {
        var context = new DefaultHttpContext();
        Assert.Equal("unknown", VisitorLoggingMiddleware.ExtractIp(context));
    }

    // --- LogVisitAsync ---

    [Fact]
    public async Task LogVisitAsync_LogsCityAndCountry_OnSuccess()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = FakeFactory("""{"status":"success","city":"Paris","country":"France"}""");
        var middleware = new VisitorLoggingMiddleware(_ => Task.CompletedTask, factory, logger);

        await middleware.LogVisitAsync("/", "1.2.3.4");

        Assert.Single(logger.Messages);
        Assert.Contains("Paris", logger.Messages[0]);
        Assert.Contains("France", logger.Messages[0]);
        Assert.Contains("1.2.3.4", logger.Messages[0]);
    }

    [Fact]
    public async Task LogVisitAsync_LogsIpOnly_WhenStatusIsNotSuccess()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = FakeFactory("""{"status":"fail","message":"reserved range"}""");
        var middleware = new VisitorLoggingMiddleware(_ => Task.CompletedTask, factory, logger);

        await middleware.LogVisitAsync("/", "192.168.1.1");

        Assert.Single(logger.Messages);
        Assert.Contains("192.168.1.1", logger.Messages[0]);
        Assert.Contains("geo lookup failed", logger.Messages[0]);
    }

    [Fact]
    public async Task LogVisitAsync_LogsIpOnly_OnHttpException()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = ThrowingFactory(new HttpRequestException("Connection refused"));
        var middleware = new VisitorLoggingMiddleware(_ => Task.CompletedTask, factory, logger);

        await middleware.LogVisitAsync("/", "1.2.3.4");

        Assert.Single(logger.Messages);
        Assert.Contains("1.2.3.4", logger.Messages[0]);
        Assert.Contains("geo error", logger.Messages[0]);
    }

    [Fact]
    public async Task LogVisitAsync_LogsIpOnly_OnInvalidJson()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = FakeFactory("not-json");
        var middleware = new VisitorLoggingMiddleware(_ => Task.CompletedTask, factory, logger);

        await middleware.LogVisitAsync("/", "1.2.3.4");

        Assert.Single(logger.Messages);
        Assert.Contains("1.2.3.4", logger.Messages[0]);
        Assert.Contains("geo error", logger.Messages[0]);
    }

    // --- InvokeAsync ---

    [Fact]
    public async Task InvokeAsync_AlwaysCallsNext_EvenIfGeoFails()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = ThrowingFactory(new HttpRequestException("unreachable"));
        var nextCalled = false;
        var middleware = new VisitorLoggingMiddleware(
            _ => { nextCalled = true; return Task.CompletedTask; },
            factory, logger);

        var context = new DefaultHttpContext();
        context.Request.Path = "/";

        await middleware.InvokeAsync(context);

        Assert.True(nextCalled);
    }

    [Fact]
    public async Task InvokeAsync_DoesNotThrow_WhenGeoLookupFails()
    {
        var logger = new CapturingLogger<VisitorLoggingMiddleware>();
        var factory = ThrowingFactory(new Exception("catastrophic failure"));
        var middleware = new VisitorLoggingMiddleware(
            _ => Task.CompletedTask,
            factory, logger);

        var context = new DefaultHttpContext();
        context.Request.Path = "/";

        var ex = await Record.ExceptionAsync(() => middleware.InvokeAsync(context));
        Assert.Null(ex);
    }

    // --- Helpers ---

    private static IHttpClientFactory FakeFactory(string responseBody)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
        };
        return new FakeHttpClientFactory(new FakeHttpMessageHandler(_ => response));
    }

    private static IHttpClientFactory ThrowingFactory(Exception ex) =>
        new FakeHttpClientFactory(new FakeHttpMessageHandler(_ => throw ex));
}

// --- Test infrastructure ---

class CapturingLogger<T> : ILogger<T>
{
    public List<string> Messages { get; } = [];
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, exception));
}

class FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
        Task.FromResult(handler(request));
}

class FakeHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new(handler);
}
