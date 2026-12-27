using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>Options for verifying a webhook with <see cref="Webhooks"/>.</summary>
public sealed class WebhookVerifyOptions
{
    /// <summary>How far the signature timestamp may be from now, in seconds. Defaults to 300.</summary>
    public int? ToleranceSeconds { get; init; }

    /// <summary>The time to check the timestamp against; defaults to now.</summary>
    public DateTimeOffset? Now { get; init; }
}

/// <summary>Signs and verifies ConsentIQ webhook signatures.</summary>
public static class Webhooks
{
    /// <summary>The header that carries the signature: <c>X-IQWorks-Signature</c>.</summary>
    public const string SignatureHeader = Protocol.SignatureHeader;

    private static readonly Regex Timestamp = new("^[0-9]{1,12}\\z", RegexOptions.CultureInvariant);
    private static readonly Regex Hex64 = new("^[0-9a-fA-F]{64}\\z", RegexOptions.CultureInvariant);

    /// <summary>
    /// The signature header value for a body: <c>t=&lt;unix seconds&gt;,v1=&lt;hex HMAC-SHA256 of "&lt;t&gt;.&lt;body&gt;"&gt;</c>.
    /// </summary>
    /// <param name="rawBody">The exact bytes sent.</param>
    /// <param name="secret">The signing secret.</param>
    /// <param name="timestamp">The time to sign with; defaults to now.</param>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    public static string Sign(ReadOnlySpan<byte> rawBody, string secret, DateTimeOffset? timestamp = null)
    {
        Secrets.Require(secret, nameof(secret));
        var t = (timestamp ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        return $"t={t},v1={Convert.ToHexString(Mac(secret, t, rawBody)).ToLowerInvariant()}";
    }

    /// <summary>The signature header value for a body, signed as its UTF-8 bytes.</summary>
    /// <param name="rawBody">The exact body sent.</param>
    /// <param name="secret">The signing secret.</param>
    /// <param name="timestamp">The time to sign with; defaults to now.</param>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    public static string Sign(string rawBody, string secret, DateTimeOffset? timestamp = null)
    {
        ArgumentNullException.ThrowIfNull(rawBody);
        return Sign(Encoding.UTF8.GetBytes(rawBody), secret, timestamp);
    }

    /// <summary>
    /// Checks a webhook from ConsentIQ against its subscription's signing secret and returns the parsed
    /// event. Pass the raw request bytes: the signature covers them, so a body parsed and re-serialized
    /// first will not verify.
    /// </summary>
    /// <param name="rawBody">The request body exactly as received.</param>
    /// <param name="signatureHeader">The value of the <see cref="SignatureHeader"/> header, or null when absent.</param>
    /// <param name="secret">The subscription's signing secret.</param>
    /// <param name="options">Tolerance and clock.</param>
    /// <returns>The verified event.</returns>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    /// <exception cref="WebhookVerificationException">The webhook does not verify.</exception>
    public static VerifiedWebhook Verify(ReadOnlySpan<byte> rawBody, string? signatureHeader, string secret, WebhookVerifyOptions? options = null)
    {
        Secrets.Require(secret, nameof(secret));
        if (options?.ToleranceSeconds is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.ToleranceSeconds, "ToleranceSeconds cannot be negative.");
        }
        if (string.IsNullOrEmpty(signatureHeader))
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.MissingSignature, $"The {SignatureHeader} header is missing.");
        }
        if (!TryParse(signatureHeader, out var timestamp, out var candidates))
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.MalformedSignature, $"The {SignatureHeader} header is not t=<seconds>,v1=<hex>.");
        }

        long tolerance = options?.ToleranceSeconds ?? Protocol.SignatureToleranceSeconds;
        var now = (options?.Now ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
        if (Math.Abs(now - long.Parse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture)) > tolerance)
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.TimestampOutOfTolerance, "The signature timestamp is too far from now.");
        }

        var expected = Mac(secret, timestamp, rawBody);
        // Every candidate is compared, without stopping at a match, so the time taken does not say which one matched.
        var matched = false;
        foreach (var candidate in candidates)
        {
            matched |= CryptographicOperations.FixedTimeEquals(Convert.FromHexString(candidate), expected);
        }
        if (!matched)
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.SignatureMismatch, "The signature does not match this body and secret.");
        }

        JsonElement root;
        try
        {
            using var document = JsonDocument.Parse(rawBody.ToArray());
            root = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.InvalidPayload, "The body is not JSON.");
        }
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("type", out var type)
            || type.ValueKind != JsonValueKind.String)
        {
            throw new WebhookVerificationException(WebhookVerificationFailure.InvalidPayload, "The body is not a ConsentIQ event.");
        }
        return new VerifiedWebhook(root);
    }

    /// <summary>Checks a webhook whose body was read as text. The body is verified as its UTF-8 bytes.</summary>
    /// <param name="rawBody">The request body exactly as received.</param>
    /// <param name="signatureHeader">The value of the <see cref="SignatureHeader"/> header, or null when absent.</param>
    /// <param name="secret">The subscription's signing secret.</param>
    /// <param name="options">Tolerance and clock.</param>
    /// <returns>The verified event.</returns>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    /// <exception cref="WebhookVerificationException">The webhook does not verify.</exception>
    public static VerifiedWebhook Verify(string rawBody, string? signatureHeader, string secret, WebhookVerifyOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(rawBody);
        return Verify(Encoding.UTF8.GetBytes(rawBody), signatureHeader, secret, options);
    }

    /// <summary>
    /// Checks a webhook, finding the signature header among the request headers by name, ignoring case.
    /// A header that appears more than once is read as its values joined with ", ", in order.
    /// </summary>
    /// <param name="rawBody">The request body exactly as received.</param>
    /// <param name="headers">The request headers.</param>
    /// <param name="secret">The subscription's signing secret.</param>
    /// <param name="options">Tolerance and clock.</param>
    /// <returns>The verified event.</returns>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    /// <exception cref="WebhookVerificationException">The webhook does not verify.</exception>
    public static VerifiedWebhook Verify(ReadOnlySpan<byte> rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, WebhookVerifyOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        var values = headers
            .Where(h => string.Equals(h.Key, SignatureHeader, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Value);
        return Verify(rawBody, Join(values), secret, options);
    }

    /// <summary>
    /// Checks a webhook against headers that carry several values per name, such as <see cref="HttpHeaders"/>.
    /// The signature header's values are joined with ", ", in order. From ASP.NET Core, pass
    /// <c>Request.Headers[Webhooks.SignatureHeader]</c> to the overload that takes the header value.
    /// </summary>
    /// <param name="rawBody">The request body exactly as received.</param>
    /// <param name="headers">The request headers.</param>
    /// <param name="secret">The subscription's signing secret.</param>
    /// <param name="options">Tolerance and clock.</param>
    /// <returns>The verified event.</returns>
    /// <exception cref="ArgumentException">The secret is empty.</exception>
    /// <exception cref="WebhookVerificationException">The webhook does not verify.</exception>
    public static VerifiedWebhook Verify(ReadOnlySpan<byte> rawBody, IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers, string secret, WebhookVerifyOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        var values = headers
            .Where(h => string.Equals(h.Key, SignatureHeader, StringComparison.OrdinalIgnoreCase))
            .SelectMany(h => h.Value);
        return Verify(rawBody, Join(values), secret, options);
    }

    private static string? Join(IEnumerable<string?> values)
    {
        var list = values.Where(v => v is not null).ToList();
        return list.Count == 0 ? null : string.Join(", ", list);
    }

    private static byte[] Mac(string secret, string timestamp, ReadOnlySpan<byte> body)
    {
        var prefix = Encoding.UTF8.GetBytes(timestamp + ".");
        var message = new byte[prefix.Length + body.Length];
        prefix.CopyTo(message, 0);
        body.CopyTo(message.AsSpan(prefix.Length));
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), message);
    }

    // Read as the server reads it: split on commas, and the first "=" splits key from value, each trimmed as
    // JavaScript trims (BOM and NBSP go, U+0085 and U+001C stay).
    // The last t counts; every v1 of exactly 64 hex characters is a candidate and other v1 values are ignored.
    private static bool TryParse(string header, out string timestamp, out List<string> candidates)
    {
        timestamp = string.Empty;
        candidates = new List<string>();
        foreach (var raw in header.Split(','))
        {
            var piece = JsText.Trim(raw);
            var eq = piece.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }
            var key = JsText.Trim(piece[..eq]);
            var value = JsText.Trim(piece[(eq + 1)..]);
            if (key == "t")
            {
                timestamp = value;
            }
            else if (key == "v1" && Hex64.IsMatch(value))
            {
                candidates.Add(value);
            }
        }
        return Timestamp.IsMatch(timestamp) && candidates.Count > 0;
    }
}
