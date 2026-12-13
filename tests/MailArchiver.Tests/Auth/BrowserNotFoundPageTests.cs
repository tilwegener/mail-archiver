using MailArchiver.Auth.Helpers;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace MailArchiver.Tests.Auth;

public sealed class BrowserNotFoundPageTests
{
    [Theory]
    [InlineData("GET", "/missing", "text/html", "document", null, true)]
    [InlineData("HEAD", "/missing", "*/*", null, null, true)]
    [InlineData("GET", "/missing", null, null, null, true)]
    [InlineData("GET", "/missing", "application/xhtml+xml", "iframe", null, true)]
    [InlineData("GET", "/missing", "text/html;q=0", null, null, false)]
    [InlineData("GET", "/missing", "application/json,*/*;q=0.1", null, null, false)]
    [InlineData("GET", "/missing", "*/*", "empty", null, false)]
    [InlineData("GET", "/missing", "*/*", null, "XMLHttpRequest", false)]
    [InlineData("POST", "/missing", "text/html", null, null, false)]
    [InlineData("GET", "/api/v1/missing", "text/html", "document", null, false)]
    [InlineData("GET", "/mcp/missing", "text/html", "document", null, false)]
    [InlineData("GET", "/apidocs/missing", "text/html", "document", null, false)]
    [InlineData("GET", "/lib/missing", "*/*", null, null, false)]
    [InlineData("GET", "/missing.css", "text/html", null, null, false)]
    public void OnlyBrowserPageRequestsAreEligible(
        string method, string path, string? accept, string? destination, string? requestedWith, bool expected)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        if (accept != null) context.Request.Headers.Accept = accept;
        if (destination != null) context.Request.Headers["Sec-Fetch-Dest"] = destination;
        if (requestedWith != null) context.Request.Headers["X-Requested-With"] = requestedWith;

        Assert.Equal(expected, BrowserNotFoundPage.IsPageRequest(context));
    }
}
