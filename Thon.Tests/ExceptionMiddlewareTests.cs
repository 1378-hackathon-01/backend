using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Thon.App.Exceptions;
using Thon.Web.Exceptions;
using Thon.Web.Middlewares;

namespace Thon.Tests;

public class ExceptionMiddlewareTests
{
    private class ProductionEnvironment : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "Thon.Tests";
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private static async Task<int> StatusCodeFor(Exception exception)
    {
        var middleware = new ExceptionMiddleware(
            next: _ => throw exception,
            environment: new ProductionEnvironment(),
            logger: NullLogger<ExceptionMiddleware>.Instance);

        var context = new DefaultHttpContext();
        await middleware.InvokeAsync(context);

        return context.Response.StatusCode;
    }

    public static TheoryData<Exception, int> Cases => new()
    {
        { new ThonArgumentException(), 400 },
        { new ThonApiBadRequestException(), 400 },
        { new ArgumentNullException(), 400 },
        { new ThonApiUnauthorizedException(), 401 },
        { new ThonApiForbiddenException(), 403 },
        { new ThonNotFoundException(), 404 },
        { new ThonApiNotFoundException(), 404 },
        { new ThonConflictException(), 409 },
        { new ThonApiConflictException(), 409 },
        { new InvalidOperationException(), 500 },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task MapsExceptionToStatusCode(Exception exception, int expected)
    {
        Assert.Equal(expected, await StatusCodeFor(exception));
    }

    [Fact]
    public async Task PassesThroughWhenNoException()
    {
        var middleware = new ExceptionMiddleware(
            next: context => { context.Response.StatusCode = 200; return Task.CompletedTask; },
            environment: new ProductionEnvironment(),
            logger: NullLogger<ExceptionMiddleware>.Instance);

        var context = new DefaultHttpContext();
        await middleware.InvokeAsync(context);

        Assert.Equal(200, context.Response.StatusCode);
    }
}
