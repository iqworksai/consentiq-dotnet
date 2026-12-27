// Code generated from the ConsentIQ OpenAPI spec. DO NOT EDIT.
#nullable enable

using System.Collections.Generic;

namespace IQWorks.ConsentIQ.Generated;

/// <summary>Sent as code on a 409 from collect with an Idempotency-Key. idempotency_in_progress: try again shortly. idempotency_key_reused: the key was used for a different request.</summary>
public static class ConflictCode
{
    public const string IdempotencyInProgress = "idempotency_in_progress";
    public const string IdempotencyKeyReused = "idempotency_key_reused";

    public static readonly IReadOnlyList<string> All = new[] { IdempotencyInProgress, IdempotencyKeyReused };
}

public static class ConsentVariant
{
    public const string Adult = "adult";
    public const string Child = "child";

    public static readonly IReadOnlyList<string> All = new[] { Adult, Child };
}

public static class DecisionStatus
{
    public const string Denied = "denied";
    public const string Granted = "granted";

    public static readonly IReadOnlyList<string> All = new[] { Denied, Granted };
}

/// <summary>Every errorCode the endpoints here send. Each operation lists its own under x-error-codes.</summary>
public static class ErrorCode
{
    public const string CaptchaFailed = "CAPTCHA_FAILED";
    public const string CaptchaRequired = "CAPTCHA_REQUIRED";
    public const string Conflict = "CONFLICT";
    public const string Forbidden = "FORBIDDEN";
    public const string IdentityNotVerified = "IDENTITY_NOT_VERIFIED";
    public const string InternalError = "INTERNAL_ERROR";
    public const string InvalidInput = "INVALID_INPUT";
    public const string MissingRequiredField = "MISSING_REQUIRED_FIELD";
    public const string NotFound = "NOT_FOUND";
    public const string OriginNotAllowed = "ORIGIN_NOT_ALLOWED";
    public const string PayloadTooLarge = "PAYLOAD_TOO_LARGE";
    public const string RateLimited = "RATE_LIMITED";
    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string ValidationError = "VALIDATION_ERROR";

    public static readonly IReadOnlyList<string> All = new[] { CaptchaFailed, CaptchaRequired, Conflict, Forbidden, IdentityNotVerified, InternalError, InvalidInput, MissingRequiredField, NotFound, OriginNotAllowed, PayloadTooLarge, RateLimited, ServiceUnavailable, Unauthorized, ValidationError };
}

/// <summary>A machine-readable error value some answers carry in place of prose. captcha_required: show a captcha and send the same request again with captchaToken.</summary>
public static class ErrorReason
{
    public const string CaptchaRequired = "captcha_required";

    public static readonly IReadOnlyList<string> All = new[] { CaptchaRequired };
}

public static class IdentifierType
{
    public const string Email = "email";
    public const string Phone = "phone";

    public static readonly IReadOnlyList<string> All = new[] { Email, Phone };
}

public static class InboundDsrStatus
{
    public const string Completed = "Completed";
    public const string Rejected = "Rejected";

    public static readonly IReadOnlyList<string> All = new[] { Completed, Rejected };
}

public static class InboundEventType
{
    public const string ConsentAsserted = "consent.asserted";
    public const string ConsentWithdrawn = "consent.withdrawn";
    public const string DsrStatusUpdate = "dsr.status_update";

    public static readonly IReadOnlyList<string> All = new[] { ConsentAsserted, ConsentWithdrawn, DsrStatusUpdate };
}

public static class InboundStatus
{
    public const string Accepted = "accepted";
    public const string Applied = "applied";
    public const string Ignored = "ignored";

    public static readonly IReadOnlyList<string> All = new[] { Accepted, Applied, Ignored };
}

public static class ServerChannel
{
    public const string Api = "api";
    public const string Chatbot = "chatbot";
    public const string Ivr = "ivr";

    public static readonly IReadOnlyList<string> All = new[] { Api, Chatbot, Ivr };
}

public static class TextDirection
{
    public const string Ltr = "ltr";
    public const string Rtl = "rtl";

    public static readonly IReadOnlyList<string> All = new[] { Ltr, Rtl };
}

/// <summary>The state of one purpose, category or channel decision: granted, denied, or withdrawn after it was granted.</summary>
public static class WebhookDecisionStatus
{
    public const string Denied = "denied";
    public const string Granted = "granted";
    public const string Withdrawn = "withdrawn";

    public static readonly IReadOnlyList<string> All = new[] { Denied, Granted, Withdrawn };
}

/// <summary>Why a receiver refuses a webhook. The SDK test vectors use these as their expected outcomes.</summary>
public static class WebhookVerificationFailure
{
    public const string InvalidPayload = "invalid_payload";
    public const string MalformedSignature = "malformed_signature";
    public const string MissingSignature = "missing_signature";
    public const string SignatureMismatch = "signature_mismatch";
    public const string TimestampOutOfTolerance = "timestamp_out_of_tolerance";

    public static readonly IReadOnlyList<string> All = new[] { InvalidPayload, MalformedSignature, MissingSignature, SignatureMismatch, TimestampOutOfTolerance };
}
