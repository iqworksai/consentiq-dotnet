using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>
/// Sends events to a ConsentIQ inbound webhook endpoint. Each request is signed afresh on every attempt,
/// and a resend keeps the same event_id, so ConsentIQ applies an event once however many times it arrives.
/// Needs no API key.
/// </summary>
public sealed class InboundWebhook : IDisposable
{
    private readonly HttpClient _http;
    private readonly bool _ownsHttp;
    private readonly HttpSender _sender;
    private readonly Uri _url;
    private readonly string _secret;

    /// <summary>Creates an endpoint with its own <see cref="HttpClient"/>, disposed with it.</summary>
    /// <param name="options">The endpoint URL, signing secret and retry settings.</param>
    /// <exception cref="ArgumentException">The URL is not http(s) or the secret is empty.</exception>
    public InboundWebhook(InboundWebhookOptions options)
        : this(null, options, ownsHttp: true)
    {
    }

    /// <summary>Creates an endpoint on an <see cref="HttpClient"/> you manage, such as one from <c>IHttpClientFactory</c>.</summary>
    /// <param name="httpClient">The HttpClient to send with. It is not disposed.</param>
    /// <param name="options">The endpoint URL, signing secret and retry settings.</param>
    /// <exception cref="ArgumentException">The URL is not http(s) or the secret is empty.</exception>
    public InboundWebhook(HttpClient httpClient, InboundWebhookOptions options)
        : this(httpClient ?? throw new ArgumentNullException(nameof(httpClient)), options, ownsHttp: false)
    {
    }

    private InboundWebhook(HttpClient? httpClient, InboundWebhookOptions options, bool ownsHttp)
    {
        ArgumentNullException.ThrowIfNull(options);
        var url = Urls.RequireHttp(options.Url, nameof(options), "Url must be the endpoint URL from ConsentIQ, starting with https://");
        Secrets.Require(options.Secret, nameof(options));
        options.ValidateHttp();
        _url = new Uri(url);
        _secret = options.Secret;
        _ownsHttp = ownsHttp;
        _http = httpClient ?? DefaultHttp.Create();
        _sender = new HttpSender(_http, options);
    }

    /// <summary>Records consent the person gave in one of your own systems.</summary>
    /// <param name="input">The person and their decisions.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <exception cref="ConsentIQException">ConsentIQ refused the event or could not be reached.</exception>
    public Task<InboundResult> AssertConsentAsync(InboundConsentInput input, CancellationToken cancellationToken = default) =>
        ConsentAsync(InboundEventType.ConsentAsserted, input, cancellationToken);

    /// <summary>Records a withdrawal the person made in one of your own systems.</summary>
    /// <param name="input">The person and their decisions.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <exception cref="ConsentIQException">ConsentIQ refused the event or could not be reached.</exception>
    public Task<InboundResult> WithdrawConsentAsync(InboundConsentInput input, CancellationToken cancellationToken = default) =>
        ConsentAsync(InboundEventType.ConsentWithdrawn, input, cancellationToken);

    /// <summary>Closes a rights request that your own team fulfilled or rejected.</summary>
    /// <param name="input">The request and its new status.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <exception cref="ConsentIQException">ConsentIQ refused the event or could not be reached.</exception>
    public Task<InboundResult> UpdateDsrStatusAsync(InboundDsrStatusInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        return SendAsync(
            new InboundEvent
            {
                EventId = input.EventId ?? Guid.NewGuid().ToString("D"),
                Type = InboundEventType.DsrStatusUpdate,
                OccurredAt = JsonUtil.IsoTimestamp(input.OccurredAt),
                RequestId = input.RequestId,
                Status = input.Status,
            },
            cancellationToken);
    }

    /// <summary>Disposes the HttpClient when this endpoint created it.</summary>
    public void Dispose()
    {
        if (_ownsHttp)
        {
            _http.Dispose();
        }
    }

    private Task<InboundResult> ConsentAsync(string type, InboundConsentInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return SendAsync(
            new InboundEvent
            {
                EventId = input.EventId ?? Guid.NewGuid().ToString("D"),
                Type = type,
                OccurredAt = JsonUtil.IsoTimestamp(input.OccurredAt),
                Identifier = input.Identifier,
                Decisions = input.Decisions,
            },
            cancellationToken);
    }

    private async Task<InboundResult> SendAsync(InboundEvent inboundEvent, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(inboundEvent, JsonUtil.Options);
        var answer = await _sender.SendAsync<InboundResponse>(
            new HttpCall(
                new HttpMethod(Operations.SendInboundEvent.Method),
                _url,
                body,
                () => new[] { new KeyValuePair<string, string>(Protocol.SignatureHeader, Webhooks.Sign(body, _secret)) }),
            cancellationToken).ConfigureAwait(false);
        return new InboundResult
        {
            EventId = inboundEvent.EventId,
            Id = answer.Body.EventId,
            Status = answer.Body.Status,
            Duplicate = answer.Body.Duplicate ?? false,
        };
    }
}
