using Microsoft.AspNetCore.Http;

namespace MailArchiver.Auth.Helpers;

internal static class BrowserNotFoundPage
{
    internal const string Route = "/status/not-found";

    private static readonly string[] NonPagePrefixes =
        ["/api", "/mcp", "/apidocs", "/css", "/js", "/lib", "/images", "/icons", "/fonts"];

    internal static bool IsPageRequest(HttpContext context)
    {
        var request = context.Request;
        if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
            return false;

        if (NonPagePrefixes.Any(prefix => request.Path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
            || Path.HasExtension(request.Path.Value))
            return false;

        if (string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            return false;

        var destination = request.Headers["Sec-Fetch-Dest"].ToString();
        if (destination.Length != 0 && destination is not ("document" or "iframe" or "frame"))
            return false;

        var accept = request.GetTypedHeaders().Accept;
        return accept.Count == 0
            || accept.Any(type => type.Quality != 0 &&
                (type.MediaType.Equals("text/html", StringComparison.OrdinalIgnoreCase)
                || type.MediaType.Equals("application/xhtml+xml", StringComparison.OrdinalIgnoreCase)))
            || (accept.All(type => type.MediaType.Equals("*/*", StringComparison.OrdinalIgnoreCase))
                && accept.Any(type => type.Quality != 0));
    }
}
