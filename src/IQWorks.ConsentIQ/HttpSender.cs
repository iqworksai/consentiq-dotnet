using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

internal sealed record HttpCall(
    HttpMethod Method,
    Uri Uri,
    byte[]? Body = null,
    Func<IEnumerable<KeyValuePair<string, string>>>? Headers = null,
    string? IdempotencyKey = null);

internal sealed record HttpAnswer<T>(int Status, T Body, HttpResponseHeaders Headers);

/// <summary>
/// Every request this SDK sends is safe to repeat: reads, a consent save carrying an Idempotency-Key,
/// and an inbound event carrying its event_id. So network failures, timeouts and transient statuses
/// are all retried with the same request.
/// </summary>
internal sealed class HttpSender
{
    private static readonly HashSet<int> RetryStatuses = new() { 429, 500, 502, 503, 504 };
    private static readonly string UserAgent = $"consentiq-dotnet/{SdkInfo.Version}";

    internal const int MaxBodyBytes = 10 * 1024 * 1024;

    private readonly HttpClient _http;
    private readonly TimeSpan _timeout;
    private readonly int _retries;
    private readonly TimeSpan _baseDelay;
    private readonly TimeSpan _maxDelay;

    internal HttpSender(HttpClient http, ConsentIQHttpOptions options)
    {
        _http = http;
        _timeout = options.Timeout;
        _retries = options.Retries;
        _baseDelay = options.BaseDelay;
        _maxDelay = options.MaxDelay;
    }

    private TimeSpan Backoff(int attempt, TimeSpan? retryAfter)
    {
        if (retryAfter is { } serverWait)
        {
            return serverWait < _maxDelay ? serverWait : _maxDelay;
        }
        // Capped in milliseconds before it becomes a TimeSpan, which overflows on a large retry count.
        var exponential = Math.Min(_baseDelay.TotalMilliseconds * Math.Pow(2, attempt), _maxDelay.TotalMilliseconds);
        var jittered = (exponential / 2) + (Random.Shared.NextDouble() * (exponential / 2));
        return TimeSpan.FromMilliseconds(Math.Min(jittered, _maxDelay.TotalMilliseconds));
    }

    // Read by hand rather than through HttpResponseHeaders.RetryAfter, so a huge delta-seconds is capped
    // before it becomes a TimeSpan instead of overflowing or being dropped.
    private TimeSpan? RetryAfter(HttpResponseHeaders headers)
    {
        if (!headers.TryGetValues("Retry-After", out var values) || values.FirstOrDefault()?.Trim() is not { Length: > 0 } value)
        {
            return null;
        }
        if (value.All(char.IsAsciiDigit))
        {
            var cap = (long)Math.Ceiling(_maxDelay.TotalSeconds);
            var seconds = value.Length > 18 ? cap : Math.Min(long.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture), cap);
            return TimeSpan.FromSeconds(seconds);
        }
        if (DateTimeOffset.TryParseExact(value, "r", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date))
        {
            var wait = date - DateTimeOffset.UtcNow;
            return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
        }
        return null;
    }

    private static async Task<(byte[]? Bytes, bool TooLarge)> ReadBodyAsync(HttpContent content, CancellationToken cancellationToken)
    {
        if (content.Headers.ContentLength > MaxBodyBytes)
        {
            return (null, true);
        }
        using var stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await stream.ReadAsync(chunk, cancellationToken).ConfigureAwait(false)) > 0)
        {
            if (buffer.Length + read > MaxBodyBytes)
            {
                return (null, true);
            }
            buffer.Write(chunk, 0, read);
        }
        return (buffer.ToArray(), false);
    }

    private static HttpRequestMessage Build(HttpCall call)
    {
        var request = new HttpRequestMessage(call.Method, call.Uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        if (call.IdempotencyKey is not null)
        {
            request.Headers.TryAddWithoutValidation(Protocol.IdempotencyHeader, call.IdempotencyKey);
        }
        if (call.Headers is not null)
        {
            foreach (var header in call.Headers())
            {
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }
        if (call.Body is not null)
        {
            request.Content = new ByteArrayContent(call.Body);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }
        return request;
    }

    internal async Task<HttpAnswer<T>> SendAsync<T>(HttpCall call, CancellationToken cancellationToken)
        where T : class
    {
        ConsentIQException? lastError = null;
        TimeSpan? retryAfter = null;
        // Kept across attempts: a refusal that follows a lost answer does not undo what that attempt did.
        var mayHaveSucceeded = false;
        var key = call.IdempotencyKey;
        for (var attempt = 0; attempt <= _retries; attempt++)
        {
            if (attempt > 0)
            {
                await Task.Delay(Backoff(attempt - 1, retryAfter), cancellationToken).ConfigureAwait(false);
            }

            int status;
            HttpResponseHeaders headers;
            JsonElement? body;
            bool tooLarge;
            bool redirected;
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeout.CancelAfter(_timeout);
                try
                {
                    using var request = Build(call);
                    using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
                    status = (int)response.StatusCode;
                    headers = response.Headers;
                    // An HttpClient you pass in may follow redirects itself; its answer then comes from another URL.
                    redirected = response.RequestMessage?.RequestUri is { } final && final != call.Uri;
                    // Inside the try: the connection can also drop or time out while the body arrives.
                    var (bytes, large) = await ReadBodyAsync(response.Content, timeout.Token).ConfigureAwait(false);
                    tooLarge = large;
                    body = bytes is null ? null : JsonUtil.ParseObject(bytes);
                }
                catch (OperationCanceledException cause) when (!cancellationToken.IsCancellationRequested)
                {
                    mayHaveSucceeded = true;
                    lastError = new ConsentIQException("ConsentIQ did not answer in time", 0, SdkErrorCode.Timeout, mayHaveSucceeded, key, innerException: cause);
                    retryAfter = null;
                    continue;
                }
                catch (Exception cause) when (cause is HttpRequestException or IOException)
                {
                    mayHaveSucceeded = true;
                    lastError = new ConsentIQException("Could not reach ConsentIQ", 0, SdkErrorCode.NetworkError, mayHaveSucceeded, key, innerException: cause);
                    retryAfter = null;
                    continue;
                }
            }

            if ((status >= 300 && status < 400) || redirected)
            {
                throw new ConsentIQException(
                    "ConsentIQ answered with a redirect, which the SDK does not follow. Check BaseUrl.",
                    status,
                    SdkErrorCode.HttpError,
                    mayHaveSucceeded,
                    key);
            }

            if (status >= 200 && status < 300)
            {
                // Not retried: the request was received, and repeating it would not change the answer.
                if (body is not { } json)
                {
                    throw new ConsentIQException(
                        tooLarge ? "ConsentIQ answered with a body over 10 MiB" : "ConsentIQ answered with something other than JSON",
                        status, SdkErrorCode.InvalidResponse, mayHaveSucceeded: true, key);
                }
                if (Read<T>(json, out var problem) is not { } value)
                {
                    throw new ConsentIQException($"ConsentIQ's answer does not match the expected shape: {problem}", status, SdkErrorCode.InvalidResponse, mayHaveSucceeded: true, key, body: json);
                }
                if (RequiredValues.FindNull(value) is { } nullField)
                {
                    throw new ConsentIQException($"ConsentIQ's answer has null in the required field {nullField}", status, SdkErrorCode.InvalidResponse, mayHaveSucceeded: true, key, body: json);
                }
                return new HttpAnswer<T>(status, value, headers);
            }

            var inProgress = status == 409 && JsonUtil.GetString(body, "code") == ConflictCode.IdempotencyInProgress;
            if (status >= 500 || inProgress)
            {
                mayHaveSucceeded = true;
            }
            var error = ConsentIQException.FromResponse(status, body, mayHaveSucceeded, key);
            if (!inProgress && !RetryStatuses.Contains(status))
            {
                throw error;
            }
            lastError = error;
            retryAfter = RetryAfter(headers);
        }
        throw lastError!;
    }

    // The generated models mark every key the spec requires with [JsonRequired], nested ones included.
    private static T? Read<T>(JsonElement json, out string problem)
        where T : class
    {
        problem = "it is empty";
        try
        {
            return json.Deserialize<T>(JsonUtil.Options);
        }
        catch (JsonException error)
        {
            problem = error.Message;
            return null;
        }
    }
}
