using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using IQWorks.ConsentIQ.Generated;
using Xunit;

namespace IQWorks.ConsentIQ.Tests;

public sealed class ClientTests
{
    private const string Collected = """{"success":true,"consentId":"c_1","proofHash":"p_1","consent":{"consentMethod":"api","consentPageId":"cp","consentedAt":"2026-01-01T00:00:00Z","decisions":{"purposes":[]},"geoCountry":"IN","privacyNotice":{"id":"n","version":3},"propertyKey":"pk","regulationApplied":"DPDP"}}""";

    private const string ConsentPointJson = """{"success":true,"token":"a/b","consentVariant":"adult","consentItems":[{"consent_item_id":"i1","label":"Marketing","description":"Offers","is_required":false,"data_items":["email"]}],"branding":{},"content":{"consentItems":[{"consent_item_id":"i1","label":"Marketing","description":"Offers","is_required":false,"data_items":["email"]}],"dpo":{},"intro":"","personalData":[],"purposeText":"","rights":[],"statement":null,"subtitle":""},"defaultLanguage":"en","dir":"ltr","identifierType":"email","isRtl":false,"lang":"hi","languages":[{"code":"en","isRtl":false}],"mode":"api","recordRefusals":true,"requireCaptcha":false,"skipIfGranted":false,"futureField":1}""";

    private static (ConsentIQClient Client, FakeHandler Handler) Create(Action<ConsentIQOptions>? configure = null)
    {
        var handler = new FakeHandler();
        var options = new ConsentIQOptions
        {
            BaseUrl = "https://consent.example.com/",
            ApiKey = "iqk_test",
            IdentitySecret = "identity-secret",
            BaseDelay = TimeSpan.Zero,
            MaxDelay = TimeSpan.Zero,
            Timeout = TimeSpan.FromSeconds(5),
        };
        configure?.Invoke(options);
        return (new ConsentIQClient(new HttpClient(handler), options), handler);
    }

    private static RecordConsentInput Input(string? key = null) => new()
    {
        Token = "cpt_1",
        Email = "person@example.com",
        Items = new Dictionary<string, bool> { ["item-1"] = true },
        IdempotencyKey = key,
    };

    [Fact]
    public async Task RecordRetriesWithTheSameKeyAndReadsReplayed()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.ServiceUnavailable, """{"errorCode":"SERVICE_UNAVAILABLE","detail":"busy"}""")
            .Respond(HttpStatusCode.TooManyRequests, """{"errorCode":"RATE_LIMITED","detail":"slow down"}""", ("Retry-After", "0"))
            .Respond(HttpStatusCode.OK, Collected, (Protocol.IdempotencyReplayedHeader, "true"));

        var result = await client.Consents.RecordAsync(Input());

        Assert.Equal("c_1", result.ConsentId);
        Assert.Equal("p_1", result.ProofHash);
        Assert.True(result.Replayed);
        Assert.Equal("DPDP", result.Consent?.RegulationApplied);
        Assert.Equal(3, handler.Requests.Count);
        var keys = handler.Requests.Select(r => r.Headers[Protocol.IdempotencyHeader]).Distinct().ToList();
        Assert.Single(keys);
        Assert.True(IdempotencyKeys.IsValid(keys[0]));
        Assert.All(handler.Requests, r => Assert.Equal("Bearer iqk_test", r.Headers["Authorization"]));
        Assert.All(handler.Requests, r => Assert.Equal("https://consent.example.com" + Operations.RecordConsent.Path, r.Uri.ToString()));
    }

    [Fact]
    public async Task RecordSendsTheCallersKeyAndBody()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input("order-1234") with { Channel = ServerChannel.Ivr, EvidenceRef = "call-9" });

        Assert.False(result.Replayed);
        var sent = handler.Requests.Single();
        Assert.Equal("order-1234", sent.Headers[Protocol.IdempotencyHeader]);
        Assert.StartsWith("application/json", sent.Headers["Content-Type"]);
        using var body = JsonDocument.Parse(sent.Body!);
        var root = body.RootElement;
        Assert.Equal("api", root.GetProperty("mode").GetString());
        Assert.Equal("cpt_1", root.GetProperty("token").GetString());
        Assert.Equal("person@example.com", root.GetProperty("email").GetString());
        Assert.True(root.GetProperty("consentItemConsents").GetProperty("item-1").GetBoolean());
        Assert.Equal("ivr", root.GetProperty("channel").GetString());
        Assert.Equal("call-9", root.GetProperty("evidenceRef").GetString());
        Assert.False(root.TryGetProperty("phone", out _));
        Assert.False(root.TryGetProperty("refusal", out _));
    }

    [Fact]
    public async Task RecordSendsARefusal()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, Collected);

        await client.Consents.RecordAsync(new RecordConsentInput { Token = "cpt_1", Phone = "+919876543210", Refusal = true });

        using var body = JsonDocument.Parse(handler.Requests.Single().Body!);
        Assert.True(body.RootElement.GetProperty("refusal").GetBoolean());
        Assert.Equal("+919876543210", body.RootElement.GetProperty("phone").GetString());
        Assert.False(body.RootElement.TryGetProperty("consentItemConsents", out _));
    }

    [Theory]
    [InlineData("short")]
    [InlineData("has space 1234")]
    [InlineData("aaaaaaaa\n")]
    public async Task RecordRefusesAnInvalidKeyBeforeSending(string key)
    {
        var (client, handler) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => client.Consents.RecordAsync(Input(key)));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RecordRefusesIncompleteInput()
    {
        var (client, handler) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => client.Consents.RecordAsync(Input() with { Phone = "+919876543210" }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Consents.RecordAsync(Input() with { Refusal = true }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.Consents.RecordAsync(Input() with { Items = null }));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RecordNeedsAnApiKey()
    {
        var (client, handler) = Create(o => o.ApiKey = null);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.Consents.RecordAsync(Input()));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task TimeoutAfterSendMayHaveSucceededAndCarriesTheKey()
    {
        var (client, handler) = Create(o =>
        {
            o.Timeout = TimeSpan.FromMilliseconds(50);
            o.Retries = 1;
        });
        handler.Hang().Hang();

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input("order-1234")));

        Assert.Equal(SdkErrorCode.Timeout, error.ErrorCode);
        Assert.Equal(0, error.Status);
        Assert.True(error.MayHaveSucceeded);
        Assert.Equal("order-1234", error.IdempotencyKey);
        Assert.Equal(2, handler.Requests.Count);
        Assert.All(handler.Requests, r => Assert.Equal("order-1234", r.Headers[Protocol.IdempotencyHeader]));
    }

    [Fact]
    public async Task NetworkFailureIsRetriedThenReported()
    {
        var (client, handler) = Create(o => o.Retries = 1);
        handler.Fail().Fail();

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.NetworkError, error.ErrorCode);
        Assert.True(error.MayHaveSucceeded);
        Assert.NotNull(error.IdempotencyKey);
    }

    [Fact]
    public async Task ProblemJsonIsMappedAndNotRetried()
    {
        var (client, handler) = Create();
        handler.Respond(
            HttpStatusCode.BadRequest,
            """{"success":false,"type":"about:blank","title":"Bad Request","status":400,"errorCode":"VALIDATION_ERROR","detail":"email is not valid","error":"email is not valid","field":"email"}""");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input("order-1234")));

        Assert.Equal(400, error.Status);
        Assert.Equal(ErrorCode.ValidationError, error.ErrorCode);
        Assert.Equal("email", error.Field);
        Assert.Equal("email is not valid", error.Message);
        Assert.False(error.MayHaveSucceeded);
        Assert.Equal("order-1234", error.IdempotencyKey);
        Assert.Equal("Bad Request", error.Problem?.Title);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task KeyReusedConflictIsNotRetried()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.Conflict, """{"errorCode":"CONFLICT","code":"idempotency_key_reused","detail":"key used for a different request"}""");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(409, error.Status);
        Assert.Equal(ErrorCode.Conflict, error.ErrorCode);
        Assert.Equal(ConflictCode.IdempotencyKeyReused, error.ConflictCode);
        Assert.False(error.MayHaveSucceeded);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task InProgressConflictIsRetried()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.Conflict, """{"errorCode":"CONFLICT","code":"idempotency_in_progress","detail":"try again"}""")
            .Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input());

        Assert.Equal("c_1", result.ConsentId);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task InProgressConflictToTheEndMayHaveSucceeded()
    {
        var (client, handler) = Create(o => o.Retries = 1);
        const string inProgress = """{"errorCode":"CONFLICT","code":"idempotency_in_progress","detail":"try again"}""";
        handler.Respond(HttpStatusCode.Conflict, inProgress).Respond(HttpStatusCode.Conflict, inProgress);

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(ConflictCode.IdempotencyInProgress, error.ConflictCode);
        Assert.True(error.MayHaveSucceeded);
    }

    [Fact]
    public async Task ARefusalAfterALostAnswerStillMayHaveSucceeded()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.BadGateway, "<html>bad gateway</html>")
            .Respond(HttpStatusCode.BadRequest, """{"errorCode":"INVALID_INPUT","detail":"no"}""");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(ErrorCode.InvalidInput, error.ErrorCode);
        Assert.True(error.MayHaveSucceeded);
    }

    [Fact]
    public async Task AProxyPageReadsAsHttpError()
    {
        var (client, handler) = Create(o => o.Retries = 0);
        handler.Respond(HttpStatusCode.BadGateway, "<html>bad gateway</html>");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.HttpError, error.ErrorCode);
        Assert.Equal(502, error.Status);
        Assert.Null(error.Body);
        Assert.Null(error.Problem);
    }

    [Fact]
    public async Task ASuccessWithoutJsonIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, "ok");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.True(error.MayHaveSucceeded);
    }

    [Fact]
    public async Task ASuccessMissingARequiredFieldIsAnInvalidResponseAndNotRetried()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, """{"success":true,"consentId":"c_1"}""");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("proofHash", error.Message);
        Assert.True(error.MayHaveSucceeded);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task ANestedRequiredFieldIsChecked()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, ConsentPointJson.Replace("\"code\":\"en\",", string.Empty));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.ConsentPoints.GetAsync("cpt_1"));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("ConsentPointLanguage", error.Message);
        Assert.Contains("code", error.Message);
        Assert.True(error.MayHaveSucceeded);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task NullInARequiredFieldThatIsNotNullableIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, Collected.Replace("\"proofHash\":\"p_1\"", "\"proofHash\":null"));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("proofHash", error.Message);
        Assert.True(error.MayHaveSucceeded);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task NullInANestedRequiredFieldIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, ConsentPointJson.Replace("\"code\":\"en\"", "\"code\":null"));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.ConsentPoints.GetAsync("cpt_1"));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("languages[0].code", error.Message);
    }

    [Fact]
    public async Task NullInARequiredListItemIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, ConsentPointJson.Replace("\"data_items\":[\"email\"]", "\"data_items\":[null]"));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.ConsentPoints.GetAsync("cpt_1"));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("data_items[0]", error.Message);
    }

    [Fact]
    public async Task ARequiredKeyThatMayBeNullMustStillBePresent()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, ConsentPointJson.Replace("\"statement\":null,", string.Empty));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.ConsentPoints.GetAsync("cpt_1"));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("statement", error.Message);
    }

    [Fact]
    public async Task ARequiredKeyHoldingNullIsAcceptedWhereTheFieldIsNullable()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, Collected.Replace("\"geoCountry\":\"IN\"", "\"geoCountry\":null"));

        var result = await client.Consents.RecordAsync(Input());

        Assert.Equal("c_1", result.ConsentId);
    }

    [Fact]
    public async Task ARecordedConsentMissingARequiredKeyIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, Collected.Replace("\"geoCountry\":\"IN\",", string.Empty));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("geoCountry", error.Message);
        Assert.True(error.MayHaveSucceeded);
    }

    [Fact]
    public async Task ASuccessOfTheWrongShapeIsAnInvalidResponse()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, """{"success":true,"consentId":7,"proofHash":"p_1"}""");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task ARedirectIsRefusedAndNotFollowed()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.Found, null, ("Location", "https://elsewhere.example.com/collect"));

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(302, error.Status);
        Assert.Equal(SdkErrorCode.HttpError, error.ErrorCode);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task ABodyOverTheCapIsRefused()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, "{\"pad\":\"" + new string('a', 10 * 1024 * 1024) + "\"}");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.InvalidResponse, error.ErrorCode);
        Assert.Contains("10 MiB", error.Message);
    }

    [Fact]
    public async Task AnOversizedErrorIsAnHttpErrorAndRetriedByItsStatus()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.ServiceUnavailable, "{\"pad\":\"" + new string('a', 10 * 1024 * 1024) + "\"}")
            .Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input());

        Assert.Equal("c_1", result.ConsentId);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task AnOversizedClientErrorIsAnHttpErrorAndNotRetried()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.BadRequest, "{\"pad\":\"" + new string('a', 10 * 1024 * 1024) + "\"}");

        var error = await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Equal(SdkErrorCode.HttpError, error.ErrorCode);
        Assert.Equal(400, error.Status);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task AHugeRetryAfterIsCappedBeforeItOverflows()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.TooManyRequests, """{"errorCode":"RATE_LIMITED","detail":"slow down"}""", ("Retry-After", "99999999999999999999999"))
            .Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input()).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal("c_1", result.ConsentId);
    }

    [Fact]
    public async Task AnHttpDateRetryAfterIsHonored()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.ServiceUnavailable, """{"errorCode":"SERVICE_UNAVAILABLE","detail":"busy"}""", ("Retry-After", DateTimeOffset.UtcNow.AddHours(1).ToString("r")))
            .Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input()).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal("c_1", result.ConsentId);
    }

    [Fact]
    public async Task ZeroRetriesMeansOneAttempt()
    {
        var (client, handler) = Create(o => o.Retries = 0);
        handler.Respond(HttpStatusCode.ServiceUnavailable, """{"errorCode":"SERVICE_UNAVAILABLE","detail":"busy"}""");

        await Assert.ThrowsAsync<ConsentIQException>(() => client.Consents.RecordAsync(Input()));

        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData("iqk_test\r\nX-Injected: 1")]
    [InlineData("iqk_test\n")]
    public void AnApiKeyWithALineBreakIsRefused(string apiKey)
    {
        Assert.Throws<ArgumentException>(() => new ConsentIQClient(new ConsentIQOptions { BaseUrl = "https://consent.example.com", ApiKey = apiKey }));
    }

    [Theory]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData("..")]
    public async Task ABlankOrDotTokenIsRefused(string token)
    {
        var (client, handler) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => client.ConsentPoints.GetAsync(token));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public void InputsLeavePersonalDataOutOfToString()
    {
        var record = Input("order-1234") with { IdentityToken = "v2.1.secret-token" };
        var status = new ConsentStatusInput { Token = "cpt_1", Identifier = "person@example.com", IdentityToken = "v2.1.secret-token" };
        var inbound = new InboundConsentInput
        {
            Identifier = new InboundIdentifier { Type = IdentifierType.Email, Value = "person@example.com" },
            Decisions = new Dictionary<string, bool> { ["i1"] = true },
        };

        foreach (var text in new[] { record.ToString(), status.ToString(), inbound.ToString() })
        {
            Assert.DoesNotContain("person@example.com", text);
            Assert.DoesNotContain("secret-token", text);
        }
        Assert.Contains("order-1234", record.ToString());
    }

    [Fact]
    public async Task RetryAfterIsCappedByMaxDelay()
    {
        var (client, handler) = Create();
        handler
            .Respond(HttpStatusCode.TooManyRequests, """{"errorCode":"RATE_LIMITED","detail":"slow down"}""", ("Retry-After", "3600"))
            .Respond(HttpStatusCode.OK, Collected);

        var result = await client.Consents.RecordAsync(Input()).WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal("c_1", result.ConsentId);
    }

    [Fact]
    public async Task CallerCancellationIsNotATimeout()
    {
        var (client, handler) = Create();
        handler.Hang();
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.Consents.RecordAsync(Input(), cancel.Token));
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task StatusSignsAnIdentityToken()
    {
        var (client, handler) = Create();
        handler.Respond(HttpStatusCode.OK, """{"success":true,"skip":true,"consentId":"c_1"}""");

        var result = await client.Consents.StatusAsync(new ConsentStatusInput { Token = "cpt_1", Identifier = " Person@Example.com " });

        Assert.True(result.Skip);
        Assert.Equal("c_1", result.ConsentId);
        Assert.Null(result.RedirectUrl);
        var sent = handler.Requests.Single();
        Assert.Equal("https://consent.example.com" + Operations.GetConsentStatus.Path, sent.Uri.ToString());
        Assert.False(sent.Headers.ContainsKey("Authorization"));
        using var body = JsonDocument.Parse(sent.Body!);
        var token = body.RootElement.GetProperty("identityToken").GetString()!;
        var parts = token.Split('.');
        Assert.Equal("v2", parts[0]);
        var exp = long.Parse(parts[1]);
        Assert.InRange(exp - DateTimeOffset.UtcNow.ToUnixTimeSeconds(), 590, 600);
        var mac = HMACSHA512.HashData(Encoding.UTF8.GetBytes("identity-secret"), Encoding.UTF8.GetBytes($"person@example.com:cpt_1:{exp}"));
        Assert.Equal(Convert.ToHexString(mac).ToLowerInvariant(), parts[2]);
        Assert.False(body.RootElement.TryGetProperty("redirect", out _));
    }

    [Fact]
    public async Task StatusSendsAGivenTokenAndRedirect()
    {
        var (client, handler) = Create(o => o.IdentitySecret = null);
        handler.Respond(HttpStatusCode.OK, """{"success":true,"skip":true,"consentId":"c_1","redirectUrl":"https://shop.example.com/back?sig=1"}""");

        var result = await client.Consents.StatusAsync(new ConsentStatusInput
        {
            Token = "cpt_1",
            Identifier = "person@example.com",
            IdentityToken = "v2.1.abc",
            Redirect = "https://shop.example.com/back",
        });

        Assert.Equal("https://shop.example.com/back?sig=1", result.RedirectUrl);
        using var body = JsonDocument.Parse(handler.Requests.Single().Body!);
        Assert.Equal("v2.1.abc", body.RootElement.GetProperty("identityToken").GetString());
        Assert.Equal("https://shop.example.com/back", body.RootElement.GetProperty("redirect").GetString());
    }

    [Fact]
    public async Task StatusNeedsASecretOrAToken()
    {
        var (client, handler) = Create(o => o.IdentitySecret = null);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.Consents.StatusAsync(new ConsentStatusInput { Token = "cpt_1", Identifier = "person@example.com" }));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task GetConsentPointEncodesTheTokenAndLanguage()
    {
        var (client, handler) = Create();
        handler.Respond(
            HttpStatusCode.OK,
            ConsentPointJson);

        var point = await client.ConsentPoints.GetAsync("a/b", "hi");

        Assert.Equal("https://consent.example.com/api/public/consent-point/a%2Fb?lang=hi", handler.Requests.Single().Uri.AbsoluteUri);
        Assert.Equal(HttpMethod.Get, handler.Requests.Single().Method);
        Assert.Equal("i1", point.ConsentItems.Single().ConsentItemId);
        Assert.Equal(ConsentVariant.Adult, point.ConsentVariant);
        Assert.True(point.AdditionalProperties!.ContainsKey("futureField"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("consent.example.com")]
    [InlineData("ftp://consent.example.com")]
    public void BaseUrlMustBeHttp(string baseUrl)
    {
        Assert.Throws<ArgumentException>(() => new ConsentIQClient(new ConsentIQOptions { BaseUrl = baseUrl }));
    }

    [Fact]
    public void VersionMatchesTheAssembly()
    {
        Assert.Equal(SdkInfo.Version + ".0", typeof(ConsentIQClient).Assembly.GetName().Version?.ToString());
    }

    [Fact]
    public void EveryNonNullFieldIsARequiredPropertyOfItsModel()
    {
        var models = typeof(Problem).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(Problem).Namespace && t.GetField("NonNullFields") is not null)
            .ToList();
        Assert.NotEmpty(models);
        foreach (var model in models)
        {
            var nonNull = (IReadOnlyList<string>)model.GetField("NonNullFields")!.GetValue(null)!;
            var required = (IReadOnlyList<string>)model.GetField("RequiredFields")!.GetValue(null)!;
            var wireNames = model.GetProperties()
                .Select(p => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name)
                .ToHashSet();
            foreach (var name in nonNull)
            {
                Assert.Contains(name, required);
                Assert.Contains(name, wireNames);
            }
        }
    }
}
