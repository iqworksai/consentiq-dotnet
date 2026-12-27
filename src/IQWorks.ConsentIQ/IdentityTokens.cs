using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>Signs v2 identity tokens and normalizes identifiers the way ConsentIQ does.</summary>
public static class IdentityTokens
{
    /// <summary>The lifetime of a token when none is given: ten minutes.</summary>
    public const int DefaultTtlSeconds = (int)Protocol.IdentityTokenDefaultTtlSeconds;

    private const int EmailMaxLength = 254;

    private static readonly Regex PhoneSeparators = new("[" + JsText.WhitespaceClass + "().-]", RegexOptions.CultureInvariant);

    // [0-9] and \z rather than \d and $: .NET's \d matches every Unicode digit and $ matches before a final newline.
    // Eight digits at least, so a number too short to be valid is refused as the server refuses it. Niue (+683)
    // and Tokelau (+690) have valid seven-digit numbers, which this refuses too: send those with an identity token.
    private static readonly Regex E164 = new(@"^\+[1-9][0-9]{7,14}\z", RegexOptions.CultureInvariant);

    private static readonly Regex Email = new(
        "^[^" + JsText.WhitespaceClass + "@]+@[^" + JsText.WhitespaceClass + "@]+\\.[^" + JsText.WhitespaceClass + "@]+\\z",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Normalizes an identifier the way ConsentIQ does before it checks a token, and refuses one the server
    /// would refuse. An email is trimmed and lowercased exactly as JavaScript's trim and toLowerCase do
    /// (so a final capital sigma becomes ς and U+0085 is kept), and must be a single address with a dot in its
    /// domain. A phone number must already carry its country code, because the server's own phone parsing
    /// cannot be reproduced here and a guess would sign a token the server refuses.
    /// </summary>
    /// <param name="identifier">The person's email, or phone number in E.164 form such as +919876543210.</param>
    /// <returns>The normalized email or E.164 phone number.</returns>
    /// <exception cref="ArgumentException">The identifier is one ConsentIQ would refuse.</exception>
    public static string NormalizeIdentifier(string identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        // Round-tripped through UTF-8 as the request carries it, so a lone surrogate becomes U+FFFD.
        var trimmed = JsText.Trim(Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(identifier)));
        if (trimmed.Contains('@'))
        {
            if (trimmed.Length > EmailMaxLength || !Email.IsMatch(trimmed))
            {
                throw new ArgumentException("An email must be a single address such as person@example.com.", nameof(identifier));
            }
            return JsText.ToLower(trimmed);
        }
        var phone = PhoneSeparators.Replace(trimmed, string.Empty);
        if (!E164.IsMatch(phone))
        {
            throw new ArgumentException("A phone number must be in E.164 form with its country code, for example +919876543210.", nameof(identifier));
        }
        return phone;
    }

    /// <summary>
    /// Signs a v2 identity token: <c>v2.&lt;expiry&gt;.&lt;hex HMAC-SHA512 of "&lt;identifier&gt;:&lt;consent point token&gt;:&lt;expiry&gt;"&gt;</c>.
    /// </summary>
    /// <param name="identifier">The person's email, or phone number in E.164 form.</param>
    /// <param name="consentPointToken">The consent point token of the consent page.</param>
    /// <param name="secret">The property's identity secret, from the property's Credentials in ConsentIQ.</param>
    /// <param name="ttlSeconds">How long the token stays valid, 1 to 3600 seconds.</param>
    /// <param name="now">The time to count the expiry from; defaults to now.</param>
    /// <returns>The identity token.</returns>
    /// <exception cref="ArgumentException">The secret is empty or the identifier is one ConsentIQ would refuse.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="ttlSeconds"/> is outside 1 to 3600.</exception>
    public static string Sign(string identifier, string consentPointToken, string secret, int ttlSeconds = DefaultTtlSeconds, DateTimeOffset? now = null)
    {
        Secrets.Require(secret, nameof(secret));
        ArgumentNullException.ThrowIfNull(consentPointToken);
        if (ttlSeconds < Protocol.IdentityTokenTtlSecondsMin || ttlSeconds > Protocol.IdentityTokenTtlSecondsMax)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ttlSeconds),
                ttlSeconds,
                $"ttlSeconds must be a whole number from {Protocol.IdentityTokenTtlSecondsMin} to {Protocol.IdentityTokenTtlSecondsMax}.");
        }
        var exp = (now ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds() + ttlSeconds;
        var normalized = NormalizeIdentifier(identifier);
        var message = string.Create(CultureInfo.InvariantCulture, $"{normalized}:{consentPointToken}:{exp}");
        var mac = HMACSHA512.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(message));
        return string.Create(CultureInfo.InvariantCulture, $"{Protocol.IdentityTokenVersion}.{exp}.{Convert.ToHexString(mac).ToLowerInvariant()}");
    }
}
