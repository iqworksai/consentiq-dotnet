using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using IQWorks.ConsentIQ.Generated;
using Xunit;

namespace IQWorks.ConsentIQ.Tests;

/// <summary>
/// Runs every case in the shared conformance vectors. CI checks the vectors repository out beside this
/// one; set CONSENTIQ_SDK_VECTORS to a vectors.json path to run them from elsewhere. A missing file fails.
/// </summary>
[Trait("Category", "Vectors")]
public sealed class VectorTests
{
    private static readonly Lazy<JsonElement> Vectors = new(Load);

    private static JsonElement Load()
    {
        var path = Environment.GetEnvironmentVariable("CONSENTIQ_SDK_VECTORS");
        if (string.IsNullOrEmpty(path))
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, "consentiq-sdk-tests", "vectors", "vectors.json");
                if (File.Exists(candidate))
                {
                    path = candidate;
                    break;
                }
            }
        }
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            throw new FileNotFoundException("consentiq-sdk-tests/vectors/vectors.json was not found; check it out beside this repository or set CONSENTIQ_SDK_VECTORS.");
        }
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        return document.RootElement.Clone();
    }

    private static IEnumerable<JsonElement> Group(string section, string group) =>
        Vectors.Value.GetProperty(section).GetProperty(group).EnumerateArray();

    private static JsonElement Case(string section, string group, string id) =>
        Group(section, group).Single(c => c.GetProperty("id").GetString() == id);

    private static TheoryData<string> Ids(string section, string group)
    {
        var data = new TheoryData<string>();
        foreach (var c in Group(section, group))
        {
            data.Add(c.GetProperty("id").GetString()!);
        }
        return data;
    }

    public static TheoryData<string> NormalizationIds() => Ids("identityToken", "normalization");

    public static TheoryData<string> IdentitySignIds() => Ids("identityToken", "sign");

    public static TheoryData<string> WebhookSignIds() => Ids("webhookSignature", "sign");

    public static TheoryData<string> WebhookVerifyIds() => Ids("webhookSignature", "verify");

    public static TheoryData<int> IdempotencyIndexes()
    {
        var data = new TheoryData<int>();
        var count = Vectors.Value.GetProperty("idempotencyKey").GetProperty("cases").GetArrayLength();
        for (var i = 0; i < count; i++)
        {
            data.Add(i);
        }
        return data;
    }

    [Fact]
    public void EveryGroupHasTheExpectedNumberOfCases()
    {
        Assert.Equal(32, Group("identityToken", "normalization").Count());
        Assert.Equal(4, Group("identityToken", "sign").Count());
        Assert.Equal(3, Group("webhookSignature", "sign").Count());
        Assert.Equal(56, Group("webhookSignature", "verify").Count());
        Assert.Equal(19, Vectors.Value.GetProperty("idempotencyKey").GetProperty("cases").GetArrayLength());
    }

    [Fact]
    public void TheVectorsMatchTheGeneratedProtocol()
    {
        var root = Vectors.Value;
        Assert.Equal(Protocol.IdentityTokenTtlSecondsMax, root.GetProperty("identityToken").GetProperty("maxTtlSeconds").GetInt64());
        Assert.Equal(Protocol.SignatureToleranceSeconds, root.GetProperty("webhookSignature").GetProperty("toleranceSeconds").GetInt64());
        Assert.Equal(Protocol.SignatureHeader, root.GetProperty("webhookSignature").GetProperty("header").GetString(), ignoreCase: true);
        Assert.Equal(Protocol.IdempotencyHeader, root.GetProperty("idempotencyKey").GetProperty("header").GetString());
        Assert.Equal(Protocol.IdempotencyKeyPatternEcma, root.GetProperty("idempotencyKey").GetProperty("pattern").GetString());
    }

    [Theory]
    [MemberData(nameof(NormalizationIds))]
    public void Normalization(string id)
    {
        var c = Case("identityToken", "normalization", id);
        var input = c.GetProperty("input").GetString()!;
        var expected = c.GetProperty("expected");
        var mayRefuse = c.TryGetProperty("sdkMayRefuse", out var flag) && flag.GetBoolean();

        string? actual;
        try
        {
            actual = IdentityTokens.NormalizeIdentifier(input);
        }
        catch (ArgumentException)
        {
            actual = null;
        }

        if (expected.ValueKind == JsonValueKind.Null)
        {
            Assert.Null(actual);
        }
        else if (actual is null)
        {
            Assert.True(mayRefuse, $"{id}: refused an input the SDK must accept");
        }
        else
        {
            Assert.Equal(expected.GetString(), actual);
        }
    }

    [Theory]
    [MemberData(nameof(IdentitySignIds))]
    public void IdentityTokenSigning(string id)
    {
        var c = Case("identityToken", "sign", id);
        var token = IdentityTokens.Sign(
            c.GetProperty("identifier").GetString()!,
            c.GetProperty("consentPointToken").GetString()!,
            c.GetProperty("secret").GetString()!,
            c.GetProperty("ttlSeconds").GetInt32(),
            DateTimeOffset.FromUnixTimeSeconds(c.GetProperty("now").GetInt64()));
        Assert.Equal(c.GetProperty("expected").GetString(), token);
    }

    [Theory]
    [MemberData(nameof(WebhookSignIds))]
    public void WebhookSigning(string id)
    {
        var c = Case("webhookSignature", "sign", id);
        var signature = Webhooks.Sign(
            c.GetProperty("body").GetString()!,
            c.GetProperty("secret").GetString()!,
            DateTimeOffset.FromUnixTimeSeconds(c.GetProperty("timestamp").GetInt64()));
        Assert.Equal(c.GetProperty("expected").GetString(), signature);
    }

    [Theory]
    [MemberData(nameof(WebhookVerifyIds))]
    public void WebhookVerification(string id)
    {
        var c = Case("webhookSignature", "verify", id);
        // A header sent more than once is an array in the vectors, so every header is passed as a list of values.
        var headers = c.GetProperty("headers").EnumerateObject()
            .Select(p => new KeyValuePair<string, IEnumerable<string>>(
                p.Name,
                p.Value.ValueKind == JsonValueKind.Array
                    ? p.Value.EnumerateArray().Select(v => v.GetString()!).ToList()
                    : new List<string> { p.Value.GetString()! }))
            .ToList();
        var options = new WebhookVerifyOptions { Now = DateTimeOffset.FromUnixTimeSeconds(c.GetProperty("now").GetInt64()) };

        string outcome;
        try
        {
            var verified = Webhooks.Verify(Encoding.UTF8.GetBytes(c.GetProperty("body").GetString()!), headers, c.GetProperty("secret").GetString()!, options);
            Assert.False(string.IsNullOrEmpty(verified.Type));
            outcome = "ok";
        }
        catch (WebhookVerificationException error)
        {
            outcome = error.Reason;
        }
        Assert.Equal(c.GetProperty("expected").GetString(), outcome);
    }

    [Theory]
    [MemberData(nameof(IdempotencyIndexes))]
    public void IdempotencyKeyValidity(int index)
    {
        var c = Vectors.Value.GetProperty("idempotencyKey").GetProperty("cases")[index];
        Assert.Equal(c.GetProperty("valid").GetBoolean(), IdempotencyKeys.IsValid(c.GetProperty("key").GetString()));
    }
}
