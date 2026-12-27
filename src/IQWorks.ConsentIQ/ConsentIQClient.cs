using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>
/// The ConsentIQ server API. Create one per process and reuse it; it is safe to share across threads.
/// Keep the API key and secrets on your server. Never send them to a browser or an app.
/// </summary>
public sealed class ConsentIQClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly bool _ownsHttp;
    private readonly ConsentIQOptions _options;

    /// <summary>Creates a client with its own <see cref="HttpClient"/>, disposed with the client.</summary>
    /// <param name="options">The host, credentials and retry settings.</param>
    /// <exception cref="ArgumentException">The base URL is missing or not http(s).</exception>
    public ConsentIQClient(ConsentIQOptions options)
        : this(null, options, ownsHttp: true)
    {
    }

    /// <summary>
    /// Creates a client on an <see cref="HttpClient"/> you manage, such as one from <c>IHttpClientFactory</c>.
    /// The client does not dispose it. Each attempt has its own timeout from <paramref name="options"/>,
    /// so leave the HttpClient's own Timeout at least as long. A redirect is refused even when the HttpClient
    /// follows it; set <c>AllowAutoRedirect = false</c> on its handler so the request never leaves for another host.
    /// </summary>
    /// <param name="httpClient">The HttpClient to send with.</param>
    /// <param name="options">The host, credentials and retry settings.</param>
    /// <exception cref="ArgumentException">The base URL is missing or not http(s).</exception>
    public ConsentIQClient(HttpClient httpClient, ConsentIQOptions options)
        : this(httpClient ?? throw new ArgumentNullException(nameof(httpClient)), options, ownsHttp: false)
    {
    }

    private ConsentIQClient(HttpClient? httpClient, ConsentIQOptions options, bool ownsHttp)
    {
        ArgumentNullException.ThrowIfNull(options);
        var baseUrl = Urls.RequireHttp(
            options.BaseUrl,
            nameof(options),
            "BaseUrl is required: the ConsentIQ host from the integration guide, starting with https://");
        options.ValidateHttp();
        HeaderValues.RefuseLineBreaks(options.ApiKey, nameof(options), "ApiKey");
        _options = options;
        _ownsHttp = ownsHttp;
        _http = httpClient ?? DefaultHttp.Create();
        var sender = new HttpSender(_http, options);
        var api = new Api(sender, baseUrl.TrimEnd('/'));
        ConsentPoints = new ConsentPointsResource(api);
        Consents = new ConsentsResource(api, options.ApiKey, options.IdentitySecret);
    }

    /// <summary>Reads consent pages.</summary>
    public ConsentPointsResource ConsentPoints { get; }

    /// <summary>Records and checks consent.</summary>
    public ConsentsResource Consents { get; }

    /// <summary>An inbound webhook endpoint that shares this client's HttpClient, timeout and retry settings.</summary>
    /// <param name="url">The endpoint URL from Settings &gt; Inbound webhooks in ConsentIQ.</param>
    /// <param name="secret">The endpoint's signing secret.</param>
    /// <exception cref="ArgumentException">The URL is not http(s) or the secret is empty.</exception>
    public InboundWebhook CreateInboundWebhook(string url, string secret) =>
        new(_http, new InboundWebhookOptions
        {
            Url = url,
            Secret = secret,
            Timeout = _options.Timeout,
            Retries = _options.Retries,
            BaseDelay = _options.BaseDelay,
            MaxDelay = _options.MaxDelay,
        });

    /// <summary>Disposes the HttpClient when the client created it.</summary>
    public void Dispose()
    {
        if (_ownsHttp)
        {
            _http.Dispose();
        }
    }
}

internal sealed class Api
{
    private readonly string _baseUrl;

    internal Api(HttpSender sender, string baseUrl)
    {
        Sender = sender;
        _baseUrl = baseUrl;
    }

    internal HttpSender Sender { get; }

    internal Uri Url(OperationDescriptor operation, IReadOnlyDictionary<string, string>? path = null, IReadOnlyDictionary<string, string?>? query = null)
    {
        var filled = operation.BuildPath(path ?? new Dictionary<string, string>());
        var pairs = query?.Where(p => !string.IsNullOrEmpty(p.Value)).Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}").ToList();
        var search = pairs is { Count: > 0 } ? "?" + string.Join("&", pairs) : string.Empty;
        return new Uri(_baseUrl + filled + search);
    }

    internal static HttpMethod Method(OperationDescriptor operation) => new(operation.Method);
}

/// <summary>Reads consent pages: <c>client.ConsentPoints</c>.</summary>
public sealed class ConsentPointsResource
{
    private readonly Api _api;

    internal ConsentPointsResource(Api api)
    {
        _api = api;
    }

    /// <summary>Reads a consent page: its consent items, notice and settings.</summary>
    /// <param name="token">The consent point token.</param>
    /// <param name="lang">A language code to read the page in; defaults to the page's own.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <exception cref="ConsentIQException">ConsentIQ refused the request or could not be reached.</exception>
    public async Task<ConsentPoint> GetAsync(string token, string? lang = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(token);
        var operation = Operations.GetConsentPoint;
        var url = _api.Url(
            operation,
            new Dictionary<string, string> { ["token"] = token },
            new Dictionary<string, string?> { ["lang"] = lang });
        var answer = await _api.Sender.SendAsync<ConsentPoint>(new HttpCall(Api.Method(operation), url), cancellationToken).ConfigureAwait(false);
        return answer.Body;
    }
}

/// <summary>Records and checks consent: <c>client.Consents</c>.</summary>
public sealed class ConsentsResource
{
    private readonly Api _api;
    private readonly string? _apiKey;
    private readonly string? _identitySecret;

    internal ConsentsResource(Api api, string? apiKey, string? identitySecret)
    {
        _api = api;
        _apiKey = apiKey;
        _identitySecret = identitySecret;
    }

    /// <summary>
    /// Records a consent decision. The save carries an idempotency key, yours or a generated one, and a
    /// timeout, network failure, 429 or 5xx is retried with the same key, so a retry returns the first
    /// record instead of creating a second one.
    /// </summary>
    /// <param name="input">The decision to record.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The recorded consent.</returns>
    /// <exception cref="InvalidOperationException">The client has no API key.</exception>
    /// <exception cref="ArgumentException">The input is incomplete, or its idempotency key is not valid.</exception>
    /// <exception cref="ConsentIQException">
    /// ConsentIQ refused the request or could not be reached. When <see cref="ConsentIQException.MayHaveSucceeded"/>
    /// is true, call again with <see cref="ConsentIQException.IdempotencyKey"/> and the same input.
    /// </exception>
    public async Task<RecordConsentResult> RecordAsync(RecordConsentInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (string.IsNullOrEmpty(_apiKey))
        {
            throw new InvalidOperationException("ApiKey is required to record consent: create a server API key under the property's Credentials.");
        }
        ArgumentException.ThrowIfNullOrEmpty(input.Token, nameof(input));
        if ((input.Email is null) == (input.Phone is null))
        {
            throw new ArgumentException("Send exactly one of Email or Phone.", nameof(input));
        }
        if (input.Refusal == (input.Items is not null))
        {
            throw new ArgumentException("Send exactly one of Items or Refusal = true.", nameof(input));
        }
        var idempotencyKey = input.IdempotencyKey ?? IdempotencyKeys.New();
        if (!IdempotencyKeys.IsValid(idempotencyKey))
        {
            throw new ArgumentException("IdempotencyKey must be 8 to 128 letters, digits, hyphens or underscores.", nameof(input));
        }

        var body = JsonSerializer.SerializeToUtf8Bytes(
            new CollectRequest
            {
                Token = input.Token,
                Mode = Protocol.CollectServerMode,
                Email = input.Email,
                Phone = input.Email is null ? input.Phone : null,
                PhoneCountry = string.IsNullOrEmpty(input.PhoneCountry) ? null : input.PhoneCountry,
                Refusal = input.Refusal ? true : null,
                ConsentItemConsents = input.Refusal ? null : input.Items,
                Channel = string.IsNullOrEmpty(input.Channel) ? null : input.Channel,
                EvidenceRef = string.IsNullOrEmpty(input.EvidenceRef) ? null : input.EvidenceRef,
                Lang = string.IsNullOrEmpty(input.Lang) ? null : input.Lang,
                IdentityToken = string.IsNullOrEmpty(input.IdentityToken) ? null : input.IdentityToken,
            },
            JsonUtil.Options);
        var apiKey = _apiKey;
        var operation = Operations.RecordConsent;
        var answer = await _api.Sender.SendAsync<CollectResponse>(
            new HttpCall(
                Api.Method(operation),
                _api.Url(operation),
                body,
                () => new[] { new KeyValuePair<string, string>("Authorization", new AuthenticationHeaderValue("Bearer", apiKey).ToString()) },
                idempotencyKey),
            cancellationToken).ConfigureAwait(false);

        var replayed = answer.Headers.TryGetValues(Protocol.IdempotencyReplayedHeader, out var values)
            && values.FirstOrDefault() == "true";
        return new RecordConsentResult
        {
            ConsentId = answer.Body.ConsentId,
            ProofHash = answer.Body.ProofHash,
            Replayed = replayed,
            Consent = answer.Body.Consent,
        };
    }

    /// <summary>
    /// Checks whether a person already consented. The client signs an identity token with its identity
    /// secret unless <see cref="ConsentStatusInput.IdentityToken"/> is given.
    /// </summary>
    /// <param name="input">Whom to check.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>Whether the person may skip the consent page.</returns>
    /// <exception cref="InvalidOperationException">No identity token was given and the client has no identity secret.</exception>
    /// <exception cref="ArgumentException">The identifier is one ConsentIQ would refuse.</exception>
    /// <exception cref="ConsentIQException">ConsentIQ refused the request or could not be reached.</exception>
    public async Task<ConsentStatusResult> StatusAsync(ConsentStatusInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        var identityToken = input.IdentityToken;
        if (string.IsNullOrEmpty(identityToken))
        {
            if (string.IsNullOrEmpty(_identitySecret))
            {
                throw new InvalidOperationException("IdentitySecret is required to check consent from a server, or pass IdentityToken.");
            }
            identityToken = IdentityTokens.Sign(input.Identifier, input.Token, _identitySecret);
        }
        var body = JsonSerializer.SerializeToUtf8Bytes(
            new ConsentStatusRequest
            {
                Token = input.Token,
                Identifier = input.Identifier,
                IdentityToken = identityToken,
                Redirect = string.IsNullOrEmpty(input.Redirect) ? null : input.Redirect,
            },
            JsonUtil.Options);
        var operation = Operations.GetConsentStatus;
        var answer = await _api.Sender.SendAsync<ConsentStatusResponse>(
            new HttpCall(Api.Method(operation), _api.Url(operation), body),
            cancellationToken).ConfigureAwait(false);
        return new ConsentStatusResult
        {
            Skip = answer.Body.Skip,
            ConsentId = string.IsNullOrEmpty(answer.Body.ConsentId) ? null : answer.Body.ConsentId,
            RedirectUrl = string.IsNullOrEmpty(answer.Body.RedirectUrl) ? null : answer.Body.RedirectUrl,
        };
    }
}
