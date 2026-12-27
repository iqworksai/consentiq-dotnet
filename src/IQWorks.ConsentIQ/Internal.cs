using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

internal static class JsonUtil
{
    internal static readonly JsonSerializerOptions Options = new();

    internal static string? GetString(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } obj
        && obj.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>Every ConsentIQ answer is a JSON object; anything else, such as a proxy's page, reads as null.</summary>
    internal static JsonElement? ParseObject(byte[] bytes)
    {
        try
        {
            using var document = JsonDocument.Parse(bytes);
            return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static string IsoTimestamp(DateTimeOffset? value) =>
        (value ?? DateTimeOffset.UtcNow).UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
}

internal static class Secrets
{
    // HMAC accepts an empty key without complaint, and anyone can make that signature.
    internal static void Require(string? secret, string paramName)
    {
        if (string.IsNullOrEmpty(secret))
        {
            throw new ArgumentException("The secret is required: it is empty or missing, so check the environment variable it comes from.", paramName);
        }
    }
}

internal static class DefaultHttp
{
    // A pooled connection is renewed every two minutes so a DNS change is picked up, and a redirect is
    // returned to the SDK, which refuses it, so the API key never goes to another host.
    internal static HttpClient Create() =>
        new(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2), AllowAutoRedirect = false })
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };
}

internal static class HeaderValues
{
    internal static void RefuseLineBreaks(string? value, string paramName, string what)
    {
        if (value is not null && value.AsSpan().IndexOfAny('\r', '\n') >= 0)
        {
            throw new ArgumentException($"{what} contains a line break; check the environment variable it comes from.", paramName);
        }
    }
}

internal static class Urls
{
    internal static string RequireHttp(string? url, string paramName, string message)
    {
        if (string.IsNullOrEmpty(url)
            || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(message, paramName);
        }
        return url;
    }
}

/// <summary>Checks an <c>Idempotency-Key</c> the way ConsentIQ does.</summary>
public static class IdempotencyKeys
{
    private static readonly Regex Pattern = new(Protocol.IdempotencyKeyRegex, RegexOptions.CultureInvariant);

    /// <summary>True when the key is 8 to 128 letters, digits, hyphens or underscores, and nothing else.</summary>
    public static bool IsValid(string? key) => key is not null && Pattern.IsMatch(key);

    internal static string New() => Guid.NewGuid().ToString("D");
}
