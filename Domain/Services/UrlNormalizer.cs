using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Services;

public static class UrlNormalizer
{
    public static string Normalize(string url)
    {
        if (string.IsNullOrWhiteSpace(url) ||
            url.Length > BookmarkConstraints.MaxUrlLength ||
            !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new InvalidBookmarkException(
                $"A valid HTTP or HTTPS URL is required (maximum {BookmarkConstraints.MaxUrlLength} characters).");
        }

        var builder = new UriBuilder(uri)
        {
            Host = uri.Host.ToLowerInvariant()
        };

        builder.Path = builder.Path.TrimEnd('/');

        if (string.IsNullOrEmpty(builder.Path))
            builder.Path = "/";

        return builder.Uri.AbsoluteUri;
    }
}