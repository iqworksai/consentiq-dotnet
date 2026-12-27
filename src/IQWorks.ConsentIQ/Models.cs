using System;
using System.Collections.Generic;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>The SDK's own version, sent in its User-Agent.</summary>
public static class SdkInfo
{
    /// <summary>The SDK version.</summary>
    public const string Version = "0.1.0";
}

/// <summary>A consent decision to record. Send <see cref="Email"/> or <see cref="Phone"/>, and <see cref="Items"/> or <see cref="Refusal"/>.</summary>
public sealed record RecordConsentInput
{
    /// <summary>The consent point token of the consent page.</summary>
    public required string Token { get; init; }

    /// <summary>The person's email, when the consent page identifies people by email.</summary>
    public string? Email { get; init; }

    /// <summary>The person's phone number in E.164 form, when the consent page identifies people by phone.</summary>
    public string? Phone { get; init; }

    /// <summary>Two-letter country code for a phone number sent without its country code.</summary>
    public string? PhoneCountry { get; init; }

    /// <summary>Consent item ID to granted (true) or declined (false). Every required item must be true.</summary>
    public IReadOnlyDictionary<string, bool>? Items { get; init; }

    /// <summary>Records an all-declined decision in place of <see cref="Items"/>.</summary>
    public bool Refusal { get; init; }

    /// <summary>Where the person agreed, one of <see cref="ServerChannel"/>. Shown on the record.</summary>
    public string? Channel { get; init; }

    /// <summary>A call ID, recording reference or conversation ID that proves the person agreed.</summary>
    public string? EvidenceRef { get; init; }

    /// <summary>Language code the notice was shown in.</summary>
    public string? Lang { get; init; }

    /// <summary>A v2 identity token, which records the consent as verified by your organization.</summary>
    public string? IdentityToken { get; init; }

    /// <summary>
    /// Makes the save safe to repeat: the same key with the same request returns the first record for
    /// a day. One is generated per call when omitted; pass your own to keep that safety across restarts.
    /// </summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>The input with the person's email, phone number and identity token left out, so it is safe to log.</summary>
    public override string ToString() =>
        $"RecordConsentInput {{ Token = {Token}, Email = {Redact(Email)}, Phone = {Redact(Phone)}, Items = {Items?.Count}, Refusal = {Refusal}, Channel = {Channel}, IdempotencyKey = {IdempotencyKey} }}";

    private static string Redact(string? value) => value is null ? "null" : "[redacted]";
}

/// <summary>A recorded consent.</summary>
public sealed record RecordConsentResult
{
    /// <summary>The consent record's ID.</summary>
    public required string ConsentId { get; init; }

    /// <summary>The record's proof hash.</summary>
    public required string ProofHash { get; init; }

    /// <summary>True when ConsentIQ answered from an earlier save with the same idempotency key.</summary>
    public bool Replayed { get; init; }

    /// <summary>What was recorded. Left out of an answer replayed for an idempotency key.</summary>
    public CapturedConsent? Consent { get; init; }
}

/// <summary>Whom to check existing consent for.</summary>
public sealed record ConsentStatusInput
{
    /// <summary>The consent point token of the consent page.</summary>
    public required string Token { get; init; }

    /// <summary>The person's email or phone number (E.164).</summary>
    public required string Identifier { get; init; }

    /// <summary>Sent as is. Without it, the client signs one with its identity secret.</summary>
    public string? IdentityToken { get; init; }

    /// <summary>
    /// A URL to have signed and returned as <see cref="ConsentStatusResult.RedirectUrl"/> when the person may
    /// skip. Its origin must be one of the consent page's redirects.
    /// </summary>
    public string? Redirect { get; init; }

    /// <summary>The input with the identifier and identity token left out, so it is safe to log.</summary>
    public override string ToString() =>
        $"ConsentStatusInput {{ Token = {Token}, Identifier = [redacted], IdentityToken = {(IdentityToken is null ? "null" : "[redacted]")}, Redirect = {Redirect} }}";
}

/// <summary>Whether the person already consented.</summary>
public sealed record ConsentStatusResult
{
    /// <summary>True when the person already holds a current consent with every required item granted.</summary>
    public bool Skip { get; init; }

    /// <summary>The consent record, when <see cref="Skip"/> is true.</summary>
    public string? ConsentId { get; init; }

    /// <summary>The signed redirect, when <see cref="Skip"/> is true and a redirect was asked for.</summary>
    public string? RedirectUrl { get; init; }
}

/// <summary>Consent a person gave or withdrew in one of your own systems.</summary>
public sealed record InboundConsentInput
{
    /// <summary>The person, by email or phone number.</summary>
    public required InboundIdentifier Identifier { get; init; }

    /// <summary>Consent item ID to true (granted) or false (withdrawn), 1 to 200 items.</summary>
    public required IReadOnlyDictionary<string, bool> Decisions { get; init; }

    /// <summary>Your own ID for this event; a resend with the same ID is ignored. Generated when omitted.</summary>
    public string? EventId { get; init; }

    /// <summary>When it happened in your system. Defaults to now.</summary>
    public DateTimeOffset? OccurredAt { get; init; }

    /// <summary>The input with the person's identifier left out, so it is safe to log.</summary>
    public override string ToString() =>
        $"InboundConsentInput {{ Identifier = [redacted], Decisions = {Decisions?.Count}, EventId = {EventId}, OccurredAt = {OccurredAt:O} }}";
}

/// <summary>A rights request your own team fulfilled or rejected.</summary>
public sealed record InboundDsrStatusInput
{
    /// <summary>The ID ConsentIQ shows for the request, such as DSR-0042.</summary>
    public required string RequestId { get; init; }

    /// <summary>The new status, one of <see cref="InboundDsrStatus"/>.</summary>
    public required string Status { get; init; }

    /// <summary>Your own ID for this event; a resend with the same ID is ignored. Generated when omitted.</summary>
    public string? EventId { get; init; }

    /// <summary>When it happened in your system. Defaults to now.</summary>
    public DateTimeOffset? OccurredAt { get; init; }
}

/// <summary>ConsentIQ's answer to an inbound event.</summary>
public sealed record InboundResult
{
    /// <summary>The event ID sent, yours or the generated one.</summary>
    public required string EventId { get; init; }

    /// <summary>ConsentIQ's own ID for the event.</summary>
    public required string Id { get; init; }

    /// <summary>One of <see cref="InboundStatus"/>.</summary>
    public required string Status { get; init; }

    /// <summary>True when ConsentIQ had already received this event ID.</summary>
    public bool Duplicate { get; init; }
}
