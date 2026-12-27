# IQWorks.ConsentIQ

Server-side .NET SDK for ConsentIQ. Record consent from your backend, check whether a person already
consented, send events from your own systems through an inbound webhook, and verify the webhooks
ConsentIQ sends you.

.NET 8 or later. No dependencies beyond the .NET base library: `HttpClient` and `System.Text.Json`.

```bash
dotnet add package IQWorks.ConsentIQ
```

## Set up

```csharp
using IQWorks.ConsentIQ;

var consentiq = new ConsentIQClient(new ConsentIQOptions
{
    BaseUrl = "https://<your ConsentIQ host>",                       // as the integration guide shows it
    ApiKey = Environment.GetEnvironmentVariable("CONSENTIQ_KEY"),    // server API key from the property's Credentials
    IdentitySecret = Environment.GetEnvironmentVariable("CONSENTIQ_IDENTITY_SECRET"), // optional, for Consents.StatusAsync
});
```

Keep the API key and secrets on your server. Never send them to a browser or an app.

Create one client and reuse it; it is safe to share across threads. To send through `IHttpClientFactory`,
pass the `HttpClient` it gives you. The client does not dispose an `HttpClient` you pass in:

```csharp
builder.Services.AddSingleton(new ConsentIQOptions { BaseUrl = "https://<your ConsentIQ host>", ApiKey = "..." });
builder.Services.AddHttpClient<ConsentIQClient>(); // uses the ConsentIQClient(HttpClient, ConsentIQOptions) constructor
```

Every method is async and takes an optional `CancellationToken`.

## Record consent

```csharp
using IQWorks.ConsentIQ.Generated;

var point = await consentiq.ConsentPoints.GetAsync("<consent point token>");
// point.ConsentItems: ConsentItemId, Label, Description, DataItems, IsRequired

var result = await consentiq.Consents.RecordAsync(new RecordConsentInput
{
    Token = "<consent point token>",
    Email = "person@example.com",                                     // or Phone = "+919876543210"
    Items = new Dictionary<string, bool> { ["<consent_item_id>"] = true }, // every required item must be true
    Channel = ServerChannel.Api,                                      // optional: api, chatbot or ivr
    EvidenceRef = "order-1234",                                       // optional: what proves the person agreed
    IdempotencyKey = "order-1234",                                    // recommended: your own ID for this one decision
});
// result.ConsentId, result.ProofHash
```

Each save carries an idempotency key, and a failed or timed-out request is retried with the same
key, so a retry returns the first record instead of creating a second one. Pass your own
`IdempotencyKey`, built from the order, call or message ID, so a repeat that starts on your side is
covered too, such as a redelivered message or a restarted process. A key is remembered for a day.

- It takes 8 to 128 letters, digits, `-` or `_`. Hash an ID that has other characters, such as a
  WhatsApp message ID: `Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(messageId)))`.
- Use a new key for each new decision. The same key with different input is refused with
  `ConflictCode` `idempotency_key_reused`.

If `RecordAsync` still fails after its retries, the error carries the key it used. Call it again with
that key and the same input:

```csharp
try
{
    await consentiq.Consents.RecordAsync(input);
}
catch (ConsentIQException error) when (error.MayHaveSucceeded)
{
    await SaveForLaterAsync(input with { IdempotencyKey = error.IdempotencyKey });
}
```

## Check existing consent

```csharp
var status = await consentiq.Consents.StatusAsync(new ConsentStatusInput
{
    Token = "<consent point token>",
    Identifier = "person@example.com",
});
// status.Skip, status.ConsentId
```

The client signs an identity token with `IdentitySecret`. To sign one yourself, for example to hand
it to a web page, use `IdentityTokens.Sign(identifier, consentPointToken, secret)`. Phone numbers
must be in E.164 form with their country code. An identifier ConsentIQ would refuse, such as an email
without a dot in its domain or a phone number too short to be valid, throws an `ArgumentException`
instead of signing a token the server cannot match. `IdentityTokens.NormalizeIdentifier` returns the
form the token is signed over.

Set `Redirect` to a URL on one of the consent page's redirect origins to get it back signed as
`RedirectUrl` when `Skip` is true.

## Send events from your systems

Create an endpoint under **Settings > Inbound webhooks** in ConsentIQ and keep its URL and signing
secret.

```csharp
var endpoint = consentiq.CreateInboundWebhook(
    Environment.GetEnvironmentVariable("CONSENTIQ_INBOUND_URL")!,
    Environment.GetEnvironmentVariable("CONSENTIQ_INBOUND_SECRET")!);

var person = new InboundIdentifier { Type = IdentifierType.Email, Value = "person@example.com" };
await endpoint.AssertConsentAsync(new InboundConsentInput
{
    Identifier = person,
    Decisions = new Dictionary<string, bool> { ["<consent_item_id>"] = true },
    EventId = "crm-event-123", // optional; a resend with the same id is ignored
});
await endpoint.WithdrawConsentAsync(new InboundConsentInput
{
    Identifier = person,
    Decisions = new Dictionary<string, bool> { ["<consent_item_id>"] = false },
});
await endpoint.UpdateDsrStatusAsync(new InboundDsrStatusInput { RequestId = "DSR-0042", Status = InboundDsrStatus.Completed });
```

`InboundWebhook` can also be created on its own, without an API key:
`new InboundWebhook(new InboundWebhookOptions { Url = ..., Secret = ... })`.

## Verify ConsentIQ's webhooks

```csharp
app.MapPost("/hooks/consentiq", async (HttpRequest request) =>
{
    using var buffer = new MemoryStream();
    await request.Body.CopyToAsync(buffer);
    try
    {
        var webhook = Webhooks.Verify(
            buffer.ToArray(),
            request.Headers[Webhooks.SignatureHeader],
            Environment.GetEnvironmentVariable("CONSENTIQ_WEBHOOK_SECRET")!);
        if (webhook.IsConsentEvent)
        {
            var data = webhook.GetConsentData()!; // data.Decisions.Purposes ...
        }
        return Results.Ok();
    }
    catch (WebhookVerificationException)
    {
        return Results.BadRequest();
    }
});
```

Pass the raw body: the signature covers the exact bytes. `Request.Headers[Webhooks.SignatureHeader]`
joins a header sent more than once, as the verifier expects; with `HttpHeaders` or a list of headers,
pass the collection itself. Several `v1` signatures may be present, such as during a secret rotation:
the webhook verifies when any of them matches. `Webhooks.Verify` throws a
`WebhookVerificationException` when the signature is missing, malformed, too old or wrong, or the
body is not a ConsentIQ event. Its `Reason` is one of the `WebhookVerificationFailure` constants
(`missing_signature`, `malformed_signature`, `timestamp_out_of_tolerance`, `signature_mismatch`,
`invalid_payload`). An empty secret throws an `ArgumentException`. The `VerifiedWebhook` it returns
reads the whole event with `AsConsentEvent()`, `AsDsrEvent()` or `AsTestEvent()` into the generated
`ConsentWebhookEvent`, `DsrWebhookEvent` or `WebhookTestEvent`, and with `AsEvent()` into the generic
`WebhookEvent` envelope for a type added after this SDK was built. `AsConsentEvent()`, `AsDsrEvent()`
and `AsTestEvent()` return null for an event of another type. All of them keep fields they do not name
and hold enum values as plain strings, so a new server value never breaks parsing.

## Errors and retries

A refused request throws `ConsentIQException` with `Status`, `ErrorCode`, `Field` and `ConflictCode`.
`ErrorCode` is one of `IQWorks.ConsentIQ.Generated.ErrorCode`, or one of `SdkErrorCode` (`TIMEOUT`,
`NETWORK_ERROR`, `INVALID_RESPONSE`, `HTTP_ERROR`) when no ConsentIQ answer carried one. Network
failures, timeouts, `429` and `5xx` answers are retried up to three times with backoff, honoring
`Retry-After`. `MayHaveSucceeded` is true when the request may have been recorded even though no
answer arrived, and `IdempotencyKey` is the key `Consents.RecordAsync` sent. Tune it with `Retries`,
`BaseDelay`, `MaxDelay` and `Timeout`; `Retries = 0` sends each request once. `Retry-After` is read
as whole seconds (digits only) or an HTTP date, capped by `MaxDelay`; any other value is ignored. Cancelling your `CancellationToken` throws
`OperationCanceledException` and is not retried.

A success answer that is not JSON, is over 10 MiB, or lacks a field the API spec requires (or holds
null in one the spec does not mark nullable, nested fields included) throws `INVALID_RESPONSE` and is
not retried. An error answer over 10 MiB is an `HTTP_ERROR`, retried or not by its status. A redirect is never followed: it throws `HTTP_ERROR`, so the API
key never goes to another host. The client's own `HttpClient` renews pooled connections every two
minutes and does not follow redirects. An `HttpClient` you pass in must not follow them either: set
`AllowAutoRedirect = false` on its handler (with `IHttpClientFactory`,
`.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false })`).
If it does follow one, the SDK refuses the answer with `HTTP_ERROR`, but by then the request may
have reached the other host with the API key. An `ApiKey` containing a line break is refused when the client is created, and the input
records leave personal data out of `ToString()`.

## Development

```bash
git clone https://github.com/iqworksai/consentiq-sdk-tests   # the shared conformance vectors (git-ignored here)
dotnet test
dotnet format --verify-no-changes
```

The tests find `consentiq-sdk-tests/vectors/vectors.json` in this folder or one above it. To use a copy
elsewhere, set `CONSENTIQ_SDK_VECTORS` to its path.

The models, enums, protocol constants, path builders and operation descriptors under
`src/IQWorks.ConsentIQ/Generated/` are generated from the ConsentIQ OpenAPI spec, API version 1.0.0
and webhook contract 2026-09-10 (`Protocol.ApiVersion` and `Protocol.WebhookContractVersion`). Do not
edit them by hand. The tests run every case in
[consentiq-sdk-tests](https://github.com/iqworksai/consentiq-sdk-tests), so identity tokens and
webhook signatures match the server and the other ConsentIQ SDKs exactly.

The package carries the assembly and its XML documentation. It ships no debug symbols.

## License

MIT
