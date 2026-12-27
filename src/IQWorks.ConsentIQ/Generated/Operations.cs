// Code generated from the ConsentIQ OpenAPI spec. DO NOT EDIT.
#nullable enable

using System;
using System.Collections.Generic;

namespace IQWorks.ConsentIQ.Generated;

/// <summary>One endpoint of the ConsentIQ server API. Path has {name} placeholders; Idempotent is true when it takes an Idempotency-Key header; Auth is "bearer", "signature" or null.</summary>
public sealed record OperationDescriptor(
    string OperationId,
    string Method,
    string Path,
    IReadOnlyList<string> PathParams,
    IReadOnlyList<string> QueryParams,
    bool Idempotent,
    string? Auth,
    string? RequestBody,
    string? Response,
    IReadOnlyList<int> SuccessStatuses,
    IReadOnlyList<string> ErrorCodes)
{
    /// <summary>The path with each parameter percent-encoded as one path segment. Throws ArgumentException when one is missing, empty, blank, "." or "..".</summary>
    public string BuildPath(IReadOnlyDictionary<string, string> parameters)
    {
        var path = Path;
        foreach (var name in PathParams)
        {
            if (!parameters.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value) || value is "." or "..")
            {
                throw new ArgumentException($"{OperationId} needs the path parameter {name}", nameof(parameters));
            }
            path = path.Replace("{" + name + "}", Uri.EscapeDataString(value));
        }
        return path;
    }
}

public static class Operations
{
    /// <summary>Read a consent page</summary>
    public static readonly OperationDescriptor GetConsentPoint = new(
        OperationId: "getConsentPoint",
        Method: "GET",
        Path: "/api/public/consent-point/{token}",
        PathParams: new[] { "token" },
        QueryParams: new[] { "lang", "ui" },
        Idempotent: false,
        Auth: null,
        RequestBody: null,
        Response: "ConsentPoint",
        SuccessStatuses: new[] { 200 },
        ErrorCodes: new[] { ErrorCode.NotFound, ErrorCode.RateLimited, ErrorCode.ServiceUnavailable });

    /// <summary>Check whether a person already consented</summary>
    public static readonly OperationDescriptor GetConsentStatus = new(
        OperationId: "getConsentStatus",
        Method: "POST",
        Path: "/api/public/consent-status",
        PathParams: Array.Empty<string>(),
        QueryParams: Array.Empty<string>(),
        Idempotent: false,
        Auth: null,
        RequestBody: "ConsentStatusRequest",
        Response: "ConsentStatusResponse",
        SuccessStatuses: new[] { 200 },
        ErrorCodes: new[] { ErrorCode.CaptchaRequired, ErrorCode.InternalError, ErrorCode.MissingRequiredField, ErrorCode.NotFound, ErrorCode.OriginNotAllowed, ErrorCode.RateLimited, ErrorCode.ServiceUnavailable });

    /// <summary>Record a consent decision</summary>
    public static readonly OperationDescriptor RecordConsent = new(
        OperationId: "recordConsent",
        Method: "POST",
        Path: "/api/public/collect",
        PathParams: Array.Empty<string>(),
        QueryParams: Array.Empty<string>(),
        Idempotent: true,
        Auth: "bearer",
        RequestBody: "CollectRequest",
        Response: "CollectResponse",
        SuccessStatuses: new[] { 200 },
        ErrorCodes: new[] { ErrorCode.CaptchaFailed, ErrorCode.CaptchaRequired, ErrorCode.Conflict, ErrorCode.Forbidden, ErrorCode.IdentityNotVerified, ErrorCode.InternalError, ErrorCode.InvalidInput, ErrorCode.MissingRequiredField, ErrorCode.NotFound, ErrorCode.OriginNotAllowed, ErrorCode.RateLimited, ErrorCode.ServiceUnavailable, ErrorCode.Unauthorized, ErrorCode.ValidationError });

    /// <summary>Send an event from your own systems</summary>
    public static readonly OperationDescriptor SendInboundEvent = new(
        OperationId: "sendInboundEvent",
        Method: "POST",
        Path: "/api/public/webhooks/in/{endpointId}",
        PathParams: new[] { "endpointId" },
        QueryParams: Array.Empty<string>(),
        Idempotent: false,
        Auth: "signature",
        RequestBody: "InboundEvent",
        Response: "InboundResponse",
        SuccessStatuses: new[] { 200, 202 },
        ErrorCodes: new[] { ErrorCode.Conflict, ErrorCode.InternalError, ErrorCode.InvalidInput, ErrorCode.MissingRequiredField, ErrorCode.NotFound, ErrorCode.PayloadTooLarge, ErrorCode.RateLimited, ErrorCode.ServiceUnavailable, ErrorCode.Unauthorized, ErrorCode.ValidationError });

    public static readonly IReadOnlyList<OperationDescriptor> All = new[] { GetConsentPoint, GetConsentStatus, RecordConsent, SendInboundEvent };
}
