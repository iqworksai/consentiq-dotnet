// Code generated from the ConsentIQ OpenAPI spec. DO NOT EDIT.
#nullable enable

using System.Collections.Generic;

namespace IQWorks.ConsentIQ.Generated;

public static class Protocol
{
    public const string ApiVersion = "1.0.0";
    public const string CollectServerMode = "api";
    public static readonly IReadOnlyList<string> ErrorReasons = new[] { "captcha_required" };
    public const string IdempotencyAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
    public static readonly IReadOnlyList<string> IdempotencyConflictCodes = new[] { "idempotency_in_progress", "idempotency_key_reused" };
    public const string IdempotencyHeader = "Idempotency-Key";
    public const long IdempotencyMaxLength = 128;
    public const long IdempotencyMinLength = 8;
    public const string IdempotencyKeyPatternEcma = "^[A-Za-z0-9_-]{8,128}$";
    public const string IdempotencyKeyRegex = "\\A[\\-0-9A-Z_a-z]{8,128}\\z";
    public const string IdempotencyReplayedHeader = "Idempotent-Replayed";
    public const long IdempotencyWindowSeconds = 86400;
    public const string IdentityTokenAlgorithm = "HMAC-SHA512";
    public const long IdentityTokenDefaultTtlSeconds = 600;
    public const string IdentityTokenFormat = "v2.<expiry unix seconds>.<hex HMAC-SHA512 of \"<identifier>:<consent point token>:<expiry>\">";
    public const long IdentityTokenTtlSecondsMax = 3600;
    public const long IdentityTokenTtlSecondsMin = 1;
    public const string IdentityTokenVersion = "v2";
    public const long InboundMaxBodyBytes = 131072;
    public const string SignatureAlgorithm = "HMAC-SHA256";
    public const string SignatureHeader = "X-IQWorks-Signature";
    public const string SignatureScheme = "t=<unix seconds>,v1=<hex HMAC-SHA256 of \"<t>.<raw body>\">";
    public const long SignatureToleranceSeconds = 300;
    public const string WebhookContractVersion = "2026-09-10";
    public static readonly IReadOnlyList<string> WebhookEventTypes = new[] { "consent.created", "consent.updated", "consent.withdrawn", "dsr.created", "dsr.status_changed", "dsr.assigned", "dsr.overdue" };
    public const string WebhookTestEventType = "webhook.test";
    public static readonly IReadOnlyList<string> WebhookVerificationFailures = new[] { "missing_signature", "malformed_signature", "timestamp_out_of_tolerance", "signature_mismatch", "invalid_payload" };
}
