using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IQWorks.ConsentIQ.Generated;
using Xunit;

namespace IQWorks.ConsentIQ.Tests;

public sealed class SigningTests
{
    private const string Secret = "whsec_test";

    [Fact]
    public void EmptySecretsAreRefusedEverywhere()
    {
        Assert.Throws<ArgumentException>(() => IdentityTokens.Sign("person@example.com", "cpt_1", ""));
        Assert.Throws<ArgumentException>(() => Webhooks.Sign("{}", ""));
        Assert.Throws<ArgumentException>(() => Webhooks.Verify("{}", "t=1,v1=ab", ""));
        Assert.Throws<ArgumentException>(() => new InboundWebhook(new InboundWebhookOptions { Url = "https://consent.example.com/in/1", Secret = "" }));
        var client = new ConsentIQClient(new ConsentIQOptions { BaseUrl = "https://consent.example.com" });
        Assert.Throws<ArgumentException>(() => client.CreateInboundWebhook("https://consent.example.com/in/1", ""));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3601)]
    public void IdentityTokenTtlIsBounded(int ttl)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => IdentityTokens.Sign("person@example.com", "cpt_1", "s", ttl));
    }

    [Theory]
    [InlineData("+٩١٩٨٧٦٥٤٣٢١٠")]
    [InlineData("person@example.com\nx@example.com")]
    public void NormalizationRefusesWhatTheServerRefuses(string identifier)
    {
        Assert.Throws<ArgumentException>(() => IdentityTokens.NormalizeIdentifier(identifier));
    }

    private const string ConsentUpdatedBody = """{"version":"2026-09-10","id":"evt_1","type":"consent.updated","occurred_at":"2026-01-01T00:00:00Z","sent_at":"2026-01-01T00:00:01Z","organization_id":"org_1","source":"consentiq","origin":"api","delivery":{"id":"d_1","subscription_id":"s_1"},"data":{"audit_log_id":"a_1","change_source":null,"changed":{"categories":[],"channels":[]},"consent_method":"api","consent_page_id":null,"consent_record_id":"r_1","consented_at":"2026-01-01T00:00:00Z","cookie_notice":null,"decisions":{"categories":[],"channels":[],"purposes":[{"consent_item_id":"i1","label":"Marketing","status":"granted","is_required":false}]},"expires_at":null,"first_consented_at":null,"geo_country":"IN","privacy_notice":{"id":"n_1","version":2},"proof":{"hash":"h","previous_hash":null},"property_id":"p_1","property_key":"pk","regulation_applied":"DPDP","subject_email_hash":null,"subject_id":"sub_1","subject_phone_hash":null,"subject_type":null,"supersedes_record_id":null,"extra":true}}""";

    [Fact]
    public void VerifyReturnsTheEventAndItsData()
    {
        const string body = ConsentUpdatedBody;
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        var header = Webhooks.Sign(body, Secret, now);

        var verified = Webhooks.Verify(body, header, Secret, new WebhookVerifyOptions { Now = now });

        Assert.Equal("consent.updated", verified.Type);
        Assert.Equal("evt_1", verified.Id);
        Assert.Equal("org_1", verified.OrganizationId);
        Assert.True(verified.IsConsentEvent);
        Assert.False(verified.IsDsrEvent);
        var data = verified.GetConsentData()!;
        Assert.Equal("r_1", data.ConsentRecordId);
        Assert.Equal(DecisionStatus.Granted, data.Decisions!.Purposes.Single().Status);
        Assert.Equal("h", data.Proof!.Hash);
        Assert.True(data.AdditionalProperties!.ContainsKey("extra"));
        Assert.Null(verified.GetDsrData());
        Assert.Null(verified.AsDsrEvent());
        Assert.Null(verified.AsTestEvent());
        var whole = verified.AsConsentEvent()!;
        Assert.Equal("evt_1", whole.Id);
        Assert.Equal("i1", whole.Data.Decisions.Purposes.Single().ConsentItemId);
    }

    [Fact]
    public void AnEventMissingARequiredKeyDoesNotFitItsType()
    {
        var body = ConsentUpdatedBody.Replace("\"geo_country\":\"IN\",", string.Empty);
        var verified = Webhooks.Verify(body, Webhooks.Sign(body, Secret), Secret);

        Assert.True(verified.IsConsentEvent);
        var error = Assert.Throws<InvalidOperationException>(() => verified.AsConsentEvent());
        Assert.Contains("geo_country", error.InnerException!.Message);
        Assert.Equal("evt_1", verified.AsEvent().Id);
    }

    [Fact]
    public void AnEventWithNullInARequiredFieldDoesNotFitItsType()
    {
        var body = ConsentUpdatedBody.Replace("\"subject_id\":\"sub_1\"", "\"subject_id\":null");
        var verified = Webhooks.Verify(body, Webhooks.Sign(body, Secret), Secret);

        var error = Assert.Throws<InvalidOperationException>(() => verified.AsConsentEvent());
        Assert.Contains("data.subject_id", error.Message);
    }

    [Fact]
    public void VerifyReadsTheTestEventAndTheGenericEnvelope()
    {
        const string body = """{"version":"2026-09-10","id":"evt_t","type":"webhook.test","occurred_at":"2026-01-01T00:00:00Z","sent_at":"2026-01-01T00:00:00Z","organization_id":"org_1","source":"iqworks","delivery":{"id":"d_1","subscription_id":null},"data":{"test":true,"message":"hello"}}""";
        var verified = Webhooks.Verify(body, Webhooks.Sign(body, Secret), Secret);

        Assert.True(verified.IsTestEvent);
        var test = verified.AsTestEvent()!;
        Assert.True(test.Data.Test);
        Assert.Equal("hello", test.Data.Message);
        Assert.Null(test.Delivery.SubscriptionId);
        var envelope = verified.AsEvent();
        Assert.Equal("evt_t", envelope.Id);
        Assert.Equal("hello", envelope.Data["message"].GetString());
        Assert.Null(verified.AsConsentEvent());
        Assert.Null(verified.GetConsentData());
    }

    [Fact]
    public void VerifyJoinsRepeatedHeadersFromHttpHeaders()
    {
        const string body = """{"type":"consent.created"}""";
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        var right = Webhooks.Sign(body, Secret, now).Split(',')[1];
        using var request = new HttpRequestMessage();
        request.Headers.TryAddWithoutValidation("x-iqworks-signature", "t=1800000000,v1=" + new string('a', 64));
        request.Headers.TryAddWithoutValidation("X-IQWorks-Signature", right);

        var verified = Webhooks.Verify(Encoding.UTF8.GetBytes(body), request.Headers, Secret, new WebhookVerifyOptions { Now = now });

        Assert.True(verified.IsConsentEvent);
    }

    [Fact]
    public void ANegativeToleranceIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Webhooks.Verify("{}", "t=1,v1=ab", Secret, new WebhookVerifyOptions { ToleranceSeconds = -1 }));
    }

    [Theory]
    [InlineData("\u03A3\u03A3@b.gr", "\u03C3\u03C2@b.gr")]
    [InlineData("\u0391\u03A3.\u0392@b.gr", "\u03B1\u03C3.\u03B2@b.gr")]
    [InlineData("\u03A3@b.gr", "\u03C3@b.gr")]
    [InlineData("\u2028User@Example.com\u3000", "user@example.com")]
    public void NormalizationFollowsJavaScript(string input, string expected)
    {
        Assert.Equal(expected, IdentityTokens.NormalizeIdentifier(input));
    }

    [Theory]
    [InlineData("abcdefgh\n")]
    [InlineData("abcdefgh\r\n")]
    [InlineData("\nabcdefgh")]
    public void IdempotencyKeysWithANewlineAreRefused(string key)
    {
        Assert.False(IdempotencyKeys.IsValid(key));
        Assert.True(IdempotencyKeys.IsValid(key.Trim()));
    }

    [Fact]
    public void VerifyUsesTheDefaultTolerance()
    {
        var header = Webhooks.Sign("{\"type\":\"webhook.test\"}", Secret, DateTimeOffset.UtcNow.AddSeconds(-Protocol.SignatureToleranceSeconds - 5));
        var error = Assert.Throws<WebhookVerificationException>(() => Webhooks.Verify("{\"type\":\"webhook.test\"}", header, Secret));
        Assert.Equal(WebhookVerificationFailure.TimestampOutOfTolerance, error.Reason);

        var fresh = Webhooks.Sign("{\"type\":\"webhook.test\"}", Secret);
        Assert.True(Webhooks.Verify("{\"type\":\"webhook.test\"}", fresh, Secret).IsTestEvent);
    }

    [Fact]
    public void VerifyHonorsACustomTolerance()
    {
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        var header = Webhooks.Sign("{\"type\":\"x\"}", Secret, now);
        var options = new WebhookVerifyOptions { Now = now.AddSeconds(20), ToleranceSeconds = 10 };
        var error = Assert.Throws<WebhookVerificationException>(() => Webhooks.Verify("{\"type\":\"x\"}", header, Secret, options));
        Assert.Equal("timestamp_out_of_tolerance", error.Reason);
    }

    [Fact]
    public void VerifyReportsAMissingHeader()
    {
        var error = Assert.Throws<WebhookVerificationException>(
            () => Webhooks.Verify(Encoding.UTF8.GetBytes("{}"), new Dictionary<string, string>(), Secret));
        Assert.Equal(WebhookVerificationFailure.MissingSignature, error.Reason);
    }

    [Fact]
    public async Task InboundEventsAreSignedAfreshAndKeepTheirEventId()
    {
        var handler = new FakeHandler();
        handler
            .Respond(HttpStatusCode.ServiceUnavailable, """{"errorCode":"SERVICE_UNAVAILABLE","detail":"busy"}""")
            .Respond(HttpStatusCode.Accepted, """{"success":true,"event_id":"ev_server","status":"accepted","duplicate":true}""");
        var endpoint = new InboundWebhook(new HttpClient(handler), new InboundWebhookOptions
        {
            Url = "https://consent.example.com/api/public/webhooks/in/ep_1",
            Secret = Secret,
            BaseDelay = TimeSpan.Zero,
        });

        var result = await endpoint.AssertConsentAsync(new InboundConsentInput
        {
            Identifier = new InboundIdentifier { Type = IdentifierType.Email, Value = "person@example.com" },
            Decisions = new Dictionary<string, bool> { ["i1"] = true },
            EventId = "crm-event-123",
            OccurredAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.FromHours(4)),
        });

        Assert.Equal("crm-event-123", result.EventId);
        Assert.Equal("ev_server", result.Id);
        Assert.Equal(InboundStatus.Accepted, result.Status);
        Assert.True(result.Duplicate);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(handler.Requests[0].Body, handler.Requests[1].Body);
        foreach (var sent in handler.Requests)
        {
            Assert.Equal(HttpMethod.Post, sent.Method);
            Assert.False(sent.Headers.ContainsKey("Authorization"));
            var verified = Webhooks.Verify(sent.Body!, sent.Headers[Protocol.SignatureHeader], Secret);
            Assert.Equal(InboundEventType.ConsentAsserted, verified.Type);
        }
        using var body = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("crm-event-123", body.RootElement.GetProperty("event_id").GetString());
        Assert.Equal("2026-01-01T23:04:05.000Z", body.RootElement.GetProperty("occurred_at").GetString());
        Assert.Equal("email", body.RootElement.GetProperty("identifier").GetProperty("type").GetString());
        Assert.True(body.RootElement.GetProperty("decisions").GetProperty("i1").GetBoolean());
    }

    [Fact]
    public async Task InboundDsrStatusGeneratesAnEventId()
    {
        var handler = new FakeHandler();
        handler.Respond(HttpStatusCode.OK, """{"success":true,"event_id":"ev_server","status":"applied"}""");
        var client = new ConsentIQClient(new HttpClient(handler), new ConsentIQOptions { BaseUrl = "https://consent.example.com" });
        var endpoint = client.CreateInboundWebhook("https://consent.example.com/api/public/webhooks/in/ep_1", Secret);

        var result = await endpoint.UpdateDsrStatusAsync(new InboundDsrStatusInput { RequestId = "DSR-0042", Status = InboundDsrStatus.Completed });

        Assert.True(IdempotencyKeys.IsValid(result.EventId));
        Assert.False(result.Duplicate);
        using var body = JsonDocument.Parse(handler.Requests.Single().Body!);
        Assert.Equal(InboundEventType.DsrStatusUpdate, body.RootElement.GetProperty("type").GetString());
        Assert.Equal("DSR-0042", body.RootElement.GetProperty("request_id").GetString());
        Assert.Equal(result.EventId, body.RootElement.GetProperty("event_id").GetString());
    }
}
