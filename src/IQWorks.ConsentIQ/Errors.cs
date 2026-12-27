using System;
using System.Text.Json;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>
/// The error codes the SDK sets itself, when no answer from ConsentIQ carries one. Every other
/// <see cref="ConsentIQException.ErrorCode"/> is one of <see cref="Generated.ErrorCode"/>.
/// </summary>
public static class SdkErrorCode
{
    /// <summary>ConsentIQ did not answer within the timeout.</summary>
    public const string Timeout = "TIMEOUT";

    /// <summary>ConsentIQ could not be reached, or the connection dropped.</summary>
    public const string NetworkError = "NETWORK_ERROR";

    /// <summary>A success status came with a body that is not the expected JSON.</summary>
    public const string InvalidResponse = "INVALID_RESPONSE";

    /// <summary>A refusal came without a ConsentIQ problem body, such as a proxy's error page.</summary>
    public const string HttpError = "HTTP_ERROR";
}

/// <summary>A request to ConsentIQ that was refused or could not be completed.</summary>
public sealed class ConsentIQException : Exception
{
    /// <summary>Creates the exception. The SDK raises it; the constructor is public so tests can create one.</summary>
    public ConsentIQException(
        string message,
        int status,
        string errorCode,
        bool mayHaveSucceeded = false,
        string? idempotencyKey = null,
        string? conflictCode = null,
        string? field = null,
        JsonElement? body = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        Status = status;
        ErrorCode = errorCode;
        MayHaveSucceeded = mayHaveSucceeded;
        IdempotencyKey = idempotencyKey;
        ConflictCode = conflictCode;
        Field = field;
        Body = body;
    }

    /// <summary>The HTTP status, or 0 when no answer arrived.</summary>
    public int Status { get; }

    /// <summary>A stable code to branch on: one of <see cref="Generated.ErrorCode"/> or <see cref="SdkErrorCode"/>.</summary>
    public string ErrorCode { get; }

    /// <summary>Which conflict a 409 reports: one of <see cref="Generated.ConflictCode"/>, such as <see cref="Generated.ConflictCode.IdempotencyKeyReused"/>.</summary>
    public string? ConflictCode { get; }

    /// <summary>The request field at fault, when there is one.</summary>
    public string? Field { get; }

    /// <summary>The JSON body of the answer, when it was a JSON object.</summary>
    public JsonElement? Body { get; }

    /// <summary>True when this request, or an earlier attempt at it, may have been recorded before it failed.</summary>
    public bool MayHaveSucceeded { get; }

    /// <summary>
    /// The key <see cref="ConsentsResource.RecordAsync"/> sent. Call it again with this key and the same
    /// input to avoid a second record.
    /// </summary>
    public string? IdempotencyKey { get; }

    /// <summary>The body read as a ConsentIQ problem, or null when it is not one.</summary>
    public Problem? Problem
    {
        get
        {
            if (Body is not { } body)
            {
                return null;
            }
            try
            {
                return body.Deserialize<Problem>();
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }

    internal static ConsentIQException FromResponse(int status, JsonElement? body, bool mayHaveSucceeded, string? idempotencyKey)
    {
        var message = JsonUtil.GetString(body, "detail") ?? JsonUtil.GetString(body, "error") ?? $"ConsentIQ answered {status}";
        return new ConsentIQException(
            message,
            status,
            JsonUtil.GetString(body, "errorCode") ?? SdkErrorCode.HttpError,
            mayHaveSucceeded,
            idempotencyKey,
            JsonUtil.GetString(body, "code"),
            JsonUtil.GetString(body, "field"),
            body);
    }
}

/// <summary>A webhook that did not verify. Answer it with a 400 and do not act on it.</summary>
public sealed class WebhookVerificationException : Exception
{
    /// <summary>Creates the exception for a reason, one of <see cref="WebhookVerificationFailure"/>.</summary>
    public WebhookVerificationException(string reason, string message)
        : base(message)
    {
        Reason = reason;
    }

    /// <summary>
    /// Why the webhook did not verify, one of <see cref="WebhookVerificationFailure"/>: missing_signature,
    /// malformed_signature, timestamp_out_of_tolerance, signature_mismatch or invalid_payload, checked in that order.
    /// </summary>
    public string Reason { get; }
}
