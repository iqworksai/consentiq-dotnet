// Code generated from the ConsentIQ OpenAPI spec. DO NOT EDIT.
#nullable enable

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IQWorks.ConsentIQ.Generated;

/// <summary>What was recorded. Sent with a new save; an answer replayed for an Idempotency-Key leaves it out.</summary>
public sealed record CapturedConsent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consentMethod", "consentPageId", "consentedAt", "decisions", "geoCountry", "privacyNotice", "propertyKey", "regulationApplied" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consentMethod", "consentPageId", "consentedAt", "decisions", "privacyNotice", "propertyKey", "regulationApplied" };

    [JsonPropertyName("consentMethod")]
    [JsonRequired]
    public string ConsentMethod { get; init; } = default!;

    [JsonPropertyName("consentPageId")]
    [JsonRequired]
    public string ConsentPageId { get; init; } = default!;

    [JsonPropertyName("consentedAt")]
    [JsonRequired]
    public string ConsentedAt { get; init; } = default!;

    [JsonPropertyName("decisions")]
    [JsonRequired]
    public CapturedConsentDecisions Decisions { get; init; } = default!;

    [JsonPropertyName("geoCountry")]
    [JsonRequired]
    public string? GeoCountry { get; init; }

    [JsonPropertyName("privacyNotice")]
    [JsonRequired]
    public CapturedConsentPrivacyNotice PrivacyNotice { get; init; } = default!;

    [JsonPropertyName("propertyKey")]
    [JsonRequired]
    public string PropertyKey { get; init; } = default!;

    [JsonPropertyName("regulationApplied")]
    [JsonRequired]
    public string RegulationApplied { get; init; } = default!;
}

public sealed record CapturedConsentDecisions
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "purposes" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "purposes" };

    [JsonPropertyName("purposes")]
    [JsonRequired]
    public IReadOnlyList<CapturedPurposeDecision> Purposes { get; init; } = default!;
}

public sealed record CapturedConsentPrivacyNotice
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "id", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "id" };

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("version")]
    [JsonRequired]
    public long? Version { get; init; }
}

public sealed record CapturedPurposeDecision
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consentItemId", "isRequired", "label", "status" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consentItemId", "isRequired", "status" };

    [JsonPropertyName("consentItemId")]
    [JsonRequired]
    public string ConsentItemId { get; init; } = default!;

    [JsonPropertyName("isRequired")]
    [JsonRequired]
    public bool IsRequired { get; init; }

    [JsonPropertyName("label")]
    [JsonRequired]
    public string? Label { get; init; }

    [JsonPropertyName("status")]
    [JsonRequired]
    public string Status { get; init; } = default!;
}

public sealed record CollectRequest
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "mode", "token" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "mode", "token" };

    /// <summary>Where the person agreed. Shown on the record. Requires an API key.</summary>
    [JsonPropertyName("channel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Channel { get; init; }

    /// <summary>Consent item ID to granted (true) or declined (false). Required unless refusal is true.</summary>
    [JsonPropertyName("consentItemConsents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, bool>? ConsentItemConsents { get; init; }

    /// <summary>Required when the consent page identifies people by email.</summary>
    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    /// <summary>Call ID, recording reference or conversation ID that proves the person agreed. Requires an API key.</summary>
    [JsonPropertyName("evidenceRef")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EvidenceRef { get; init; }

    /// <summary>A v2 identity token for this person and consent page, signed with the property's identity secret: v2.&lt;expiry unix seconds&gt;.&lt;hex HMAC-SHA512 of "&lt;identifier&gt;:&lt;consent point token&gt;:&lt;expiry&gt;"&gt;, expiring 1 to 3600 seconds from now. The record then shows the identity as verified by your organization. Required when the property requires a verified identity; a token that does not verify is refused, never ignored.</summary>
    [JsonPropertyName("identityToken")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IdentityToken { get; init; }

    /// <summary>Language code the notice was presented in.</summary>
    [JsonPropertyName("lang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Lang { get; init; }

    /// <summary>Server calls use api.</summary>
    [JsonPropertyName("mode")]
    [JsonRequired]
    public string Mode { get; init; } = default!;

    /// <summary>Caller number in E.164 form, for example +919876543210. Send phone or email, whichever the consent page identifies people by.</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Phone { get; init; }

    /// <summary>Two-letter country code, for example IN, for a phone number sent without its country code. Without it, your organization's country is used.</summary>
    [JsonPropertyName("phoneCountry")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PhoneCountry { get; init; }

    /// <summary>Record an all-declined decision.</summary>
    [JsonPropertyName("refusal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Refusal { get; init; }

    /// <summary>The consent point token of the consent page.</summary>
    [JsonPropertyName("token")]
    [JsonRequired]
    public string Token { get; init; } = default!;
}

public sealed record CollectResponse
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consentId", "proofHash", "success" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consentId", "proofHash", "success" };

    [JsonPropertyName("consent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CapturedConsent? Consent { get; init; }

    [JsonPropertyName("consentId")]
    [JsonRequired]
    public string ConsentId { get; init; } = default!;

    [JsonPropertyName("proofHash")]
    [JsonRequired]
    public string ProofHash { get; init; } = default!;

    /// <summary>Sent only for the hosted redirect and popup modes, so never in answer to mode api.</summary>
    [JsonPropertyName("redirectUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RedirectUrl { get; init; }

    [JsonPropertyName("success")]
    [JsonRequired]
    public bool Success { get; init; }
}

/// <summary>The consent.created webhook.</summary>
public sealed record ConsentCreatedEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public ConsentWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>Fields not named here are also sent; a client must ignore what it does not know.</summary>
public sealed record ConsentPoint
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "branding", "consentItems", "consentVariant", "content", "defaultLanguage", "dir", "identifierType", "isRtl", "lang", "languages", "mode", "recordRefusals", "requireCaptcha", "skipIfGranted", "success", "token" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "branding", "consentItems", "consentVariant", "content", "defaultLanguage", "dir", "identifierType", "isRtl", "lang", "languages", "mode", "recordRefusals", "requireCaptcha", "skipIfGranted", "success", "token" };

    [JsonPropertyName("branding")]
    [JsonRequired]
    public ConsentPointBranding Branding { get; init; } = default!;

    [JsonPropertyName("childrenStatementByLang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? ChildrenStatementByLang { get; init; }

    /// <summary>The same as content.consentItems.</summary>
    [JsonPropertyName("consentItems")]
    [JsonRequired]
    public IReadOnlyList<ConsentPointItem> ConsentItems { get; init; } = default!;

    [JsonPropertyName("consentVariant")]
    [JsonRequired]
    public string ConsentVariant { get; init; } = default!;

    [JsonPropertyName("content")]
    [JsonRequired]
    public ConsentPointContent Content { get; init; } = default!;

    /// <summary>The caller's country, when it could be worked out.</summary>
    [JsonPropertyName("defaultCountry")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DefaultCountry { get; init; }

    [JsonPropertyName("defaultLanguage")]
    [JsonRequired]
    public string DefaultLanguage { get; init; } = default!;

    [JsonPropertyName("dir")]
    [JsonRequired]
    public string Dir { get; init; } = default!;

    [JsonPropertyName("disabledStatementByLang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? DisabledStatementByLang { get; init; }

    [JsonPropertyName("fiduciaryLabel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FiduciaryLabel { get; init; }

    [JsonPropertyName("guardianVerificationStrict")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? GuardianVerificationStrict { get; init; }

    /// <summary>Which identifier collect needs for this page.</summary>
    [JsonPropertyName("identifierType")]
    [JsonRequired]
    public string IdentifierType { get; init; } = default!;

    [JsonPropertyName("identityVerificationEnabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IdentityVerificationEnabled { get; init; }

    [JsonPropertyName("isRtl")]
    [JsonRequired]
    public bool IsRtl { get; init; }

    [JsonPropertyName("kiosk")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Kiosk { get; init; }

    /// <summary>The language this answer is in.</summary>
    [JsonPropertyName("lang")]
    [JsonRequired]
    public string Lang { get; init; } = default!;

    [JsonPropertyName("languages")]
    [JsonRequired]
    public IReadOnlyList<ConsentPointLanguage> Languages { get; init; } = default!;

    [JsonPropertyName("minKioskVersion")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MinKioskVersion { get; init; }

    [JsonPropertyName("mode")]
    [JsonRequired]
    public string Mode { get; init; } = default!;

    [JsonPropertyName("noticeByLang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? NoticeByLang { get; init; }

    [JsonPropertyName("noticeUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NoticeUrl { get; init; }

    [JsonPropertyName("preferenceCenterUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PreferenceCenterUrl { get; init; }

    /// <summary>Older name for consentItems, with purpose_id for consent_item_id. Use consentItems.</summary>
    [Obsolete("Kept for older clients.")]
    [JsonPropertyName("purposes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Purposes { get; init; }

    [JsonPropertyName("readAloud")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReadAloud { get; init; }

    /// <summary>Whether collect accepts refusal: true.</summary>
    [JsonPropertyName("recordRefusals")]
    [JsonRequired]
    public bool RecordRefusals { get; init; }

    [JsonPropertyName("regulationLabel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RegulationLabel { get; init; }

    [JsonPropertyName("requireCaptcha")]
    [JsonRequired]
    public bool RequireCaptcha { get; init; }

    /// <summary>Whether consent-status answers a caller without an identity token.</summary>
    [JsonPropertyName("skipIfGranted")]
    [JsonRequired]
    public bool SkipIfGranted { get; init; }

    [JsonPropertyName("statementByLang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? StatementByLang { get; init; }

    [JsonPropertyName("success")]
    [JsonRequired]
    public bool Success { get; init; }

    [JsonPropertyName("token")]
    [JsonRequired]
    public string Token { get; init; } = default!;

    [JsonPropertyName("turnstileSiteKey")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TurnstileSiteKey { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentPointBranding
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = Array.Empty<string>();

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = Array.Empty<string>();

    [JsonPropertyName("companyName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CompanyName { get; init; }

    [JsonPropertyName("logoUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LogoUrl { get; init; }

    [JsonPropertyName("presentation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, JsonElement>? Presentation { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentPointContent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consentItems", "dpo", "intro", "personalData", "purposeText", "rights", "statement", "subtitle" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consentItems", "dpo", "intro", "personalData", "purposeText", "rights", "subtitle" };

    [JsonPropertyName("childrenStatement")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ChildrenStatement { get; init; }

    [JsonPropertyName("consentItems")]
    [JsonRequired]
    public IReadOnlyList<ConsentPointItem> ConsentItems { get; init; } = default!;

    [JsonPropertyName("contact")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, JsonElement>? Contact { get; init; }

    [JsonPropertyName("customTags")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, JsonElement>? CustomTags { get; init; }

    [JsonPropertyName("dpo")]
    [JsonRequired]
    public ConsentPointContentDpo Dpo { get; init; } = default!;

    [JsonPropertyName("intro")]
    [JsonRequired]
    public string Intro { get; init; } = default!;

    [JsonPropertyName("personalData")]
    [JsonRequired]
    public IReadOnlyList<string> PersonalData { get; init; } = default!;

    [JsonPropertyName("purposeText")]
    [JsonRequired]
    public string PurposeText { get; init; } = default!;

    [JsonPropertyName("retentionText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RetentionText { get; init; }

    [JsonPropertyName("rights")]
    [JsonRequired]
    public IReadOnlyList<string> Rights { get; init; } = default!;

    [JsonPropertyName("statement")]
    [JsonRequired]
    public string? Statement { get; init; }

    [JsonPropertyName("subtitle")]
    [JsonRequired]
    public string Subtitle { get; init; } = default!;

    [JsonPropertyName("ui")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, JsonElement>? Ui { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentPointContentDpo
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = Array.Empty<string>();

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = Array.Empty<string>();

    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Phone { get; init; }
}

public sealed record ConsentPointItem
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consent_item_id", "data_items", "description", "is_required", "label" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consent_item_id", "description", "is_required", "label" };

    /// <summary>The key to use in consentItemConsents.</summary>
    [JsonPropertyName("consent_item_id")]
    [JsonRequired]
    public string ConsentItemId { get; init; } = default!;

    [JsonPropertyName("data_items")]
    [JsonRequired]
    public IReadOnlyList<string>? DataItems { get; init; }

    [JsonPropertyName("description")]
    [JsonRequired]
    public string Description { get; init; } = default!;

    /// <summary>True when the consent cannot be recorded without this item granted. A marketing item is never required.</summary>
    [JsonPropertyName("is_required")]
    [JsonRequired]
    public bool IsRequired { get; init; }

    [JsonPropertyName("label")]
    [JsonRequired]
    public string Label { get; init; } = default!;
}

public sealed record ConsentPointLanguage
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "code", "isRtl" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "code", "isRtl" };

    [JsonPropertyName("code")]
    [JsonRequired]
    public string Code { get; init; } = default!;

    [JsonPropertyName("isRtl")]
    [JsonRequired]
    public bool IsRtl { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentStatusRequest
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "token" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "token" };

    /// <summary>Browser callers without an identityToken, after a 428.</summary>
    [JsonPropertyName("captchaToken")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CaptchaToken { get; init; }

    /// <summary>Accepted in place of identifier on an email page.</summary>
    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Email { get; init; }

    /// <summary>The person's email or phone number, whichever the consent page identifies people by. A server sends a phone number in E.164 form.</summary>
    [JsonPropertyName("identifier")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Identifier { get; init; }

    /// <summary>A v2 identity token for this identifier and consent point. Required from a server.</summary>
    [JsonPropertyName("identityToken")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IdentityToken { get; init; }

    /// <summary>Accepted in place of identifier on a phone page.</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Phone { get; init; }

    /// <summary>Two-letter country code for a phone number sent without its country code.</summary>
    [JsonPropertyName("phoneCountry")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PhoneCountry { get; init; }

    /// <summary>Which of the consent page's redirects to return as redirectUrl. Used only when the identity token verifies.</summary>
    [JsonPropertyName("redirect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Redirect { get; init; }

    /// <summary>The consent point token of the consent page.</summary>
    [JsonPropertyName("token")]
    [JsonRequired]
    public string Token { get; init; } = default!;
}

public sealed record ConsentStatusResponse
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "skip", "success" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "skip", "success" };

    /// <summary>Only when skip is true and the identity token verified.</summary>
    [JsonPropertyName("consentId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConsentId { get; init; }

    /// <summary>Only when skip is true and the identity token verified.</summary>
    [JsonPropertyName("redirectUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RedirectUrl { get; init; }

    /// <summary>True when the person already holds a current consent with every required item granted.</summary>
    [JsonPropertyName("skip")]
    [JsonRequired]
    public bool Skip { get; init; }

    [JsonPropertyName("success")]
    [JsonRequired]
    public bool Success { get; init; }
}

/// <summary>The consent.updated webhook.</summary>
public sealed record ConsentUpdatedEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public ConsentWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookChanges
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "categories", "channels" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "categories", "channels" };

    /// <summary>Category codes whose decision changed.</summary>
    [JsonPropertyName("categories")]
    [JsonRequired]
    public IReadOnlyList<string> Categories { get; init; } = default!;

    /// <summary>Channel codes whose decision changed.</summary>
    [JsonPropertyName("channels")]
    [JsonRequired]
    public IReadOnlyList<string> Channels { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookCodeDecision
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "code", "status" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "code", "status" };

    [JsonPropertyName("code")]
    [JsonRequired]
    public string Code { get; init; } = default!;

    [JsonPropertyName("status")]
    [JsonRequired]
    public string Status { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The data of a consent.* webhook. Data-blind: identifiers arrive only as hashes.</summary>
public sealed record ConsentWebhookData
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "audit_log_id", "change_source", "changed", "consent_method", "consent_page_id", "consent_record_id", "consented_at", "cookie_notice", "decisions", "expires_at", "first_consented_at", "geo_country", "privacy_notice", "proof", "property_id", "property_key", "regulation_applied", "subject_email_hash", "subject_id", "subject_phone_hash", "subject_type", "supersedes_record_id" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "audit_log_id", "changed", "consent_record_id", "consented_at", "decisions", "proof", "property_id", "property_key", "subject_id" };

    [JsonPropertyName("audit_log_id")]
    [JsonRequired]
    public string AuditLogId { get; init; } = default!;

    [JsonPropertyName("change_source")]
    [JsonRequired]
    public string? ChangeSource { get; init; }

    [JsonPropertyName("changed")]
    [JsonRequired]
    public ConsentWebhookChanges Changed { get; init; } = default!;

    [JsonPropertyName("consent_method")]
    [JsonRequired]
    public string? ConsentMethod { get; init; }

    [JsonPropertyName("consent_page_id")]
    [JsonRequired]
    public string? ConsentPageId { get; init; }

    [JsonPropertyName("consent_record_id")]
    [JsonRequired]
    public string ConsentRecordId { get; init; } = default!;

    [JsonPropertyName("consented_at")]
    [JsonRequired]
    public string ConsentedAt { get; init; } = default!;

    /// <summary>The cookie notice version the person saw.</summary>
    [JsonPropertyName("cookie_notice")]
    [JsonRequired]
    public ConsentWebhookNotice? CookieNotice { get; init; }

    [JsonPropertyName("decisions")]
    [JsonRequired]
    public ConsentWebhookDecisions Decisions { get; init; } = default!;

    [JsonPropertyName("expires_at")]
    [JsonRequired]
    public string? ExpiresAt { get; init; }

    [JsonPropertyName("first_consented_at")]
    [JsonRequired]
    public string? FirstConsentedAt { get; init; }

    [JsonPropertyName("geo_country")]
    [JsonRequired]
    public string? GeoCountry { get; init; }

    /// <summary>The privacy notice version the person saw.</summary>
    [JsonPropertyName("privacy_notice")]
    [JsonRequired]
    public ConsentWebhookNotice? PrivacyNotice { get; init; }

    [JsonPropertyName("proof")]
    [JsonRequired]
    public ConsentWebhookProof Proof { get; init; } = default!;

    [JsonPropertyName("property_id")]
    [JsonRequired]
    public string PropertyId { get; init; } = default!;

    /// <summary>The property's public key.</summary>
    [JsonPropertyName("property_key")]
    [JsonRequired]
    public string PropertyKey { get; init; } = default!;

    [JsonPropertyName("regulation_applied")]
    [JsonRequired]
    public string? RegulationApplied { get; init; }

    [JsonPropertyName("subject_email_hash")]
    [JsonRequired]
    public string? SubjectEmailHash { get; init; }

    /// <summary>The pseudonymous subject key.</summary>
    [JsonPropertyName("subject_id")]
    [JsonRequired]
    public string SubjectId { get; init; } = default!;

    [JsonPropertyName("subject_phone_hash")]
    [JsonRequired]
    public string? SubjectPhoneHash { get; init; }

    [JsonPropertyName("subject_type")]
    [JsonRequired]
    public string? SubjectType { get; init; }

    /// <summary>The record this one replaced, on consent.updated and consent.withdrawn.</summary>
    [JsonPropertyName("supersedes_record_id")]
    [JsonRequired]
    public string? SupersedesRecordId { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookDecisions
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "categories", "channels", "purposes" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "categories", "channels", "purposes" };

    [JsonPropertyName("categories")]
    [JsonRequired]
    public IReadOnlyList<ConsentWebhookCodeDecision> Categories { get; init; } = default!;

    [JsonPropertyName("channels")]
    [JsonRequired]
    public IReadOnlyList<ConsentWebhookCodeDecision> Channels { get; init; } = default!;

    [JsonPropertyName("purposes")]
    [JsonRequired]
    public IReadOnlyList<ConsentWebhookPurposeDecision> Purposes { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>Any consent.* webhook.</summary>
public sealed record ConsentWebhookEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public ConsentWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    /// <summary>The event type. Kept a string so a receiver built today still parses an event type added later.</summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookNotice
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "id", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "id" };

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("version")]
    [JsonRequired]
    public long? Version { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookProof
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "hash", "previous_hash" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "hash" };

    [JsonPropertyName("hash")]
    [JsonRequired]
    public string Hash { get; init; } = default!;

    [JsonPropertyName("previous_hash")]
    [JsonRequired]
    public string? PreviousHash { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record ConsentWebhookPurposeDecision
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "consent_item_id", "is_required", "label", "status" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "consent_item_id", "status" };

    [JsonPropertyName("consent_item_id")]
    [JsonRequired]
    public string ConsentItemId { get; init; } = default!;

    [JsonPropertyName("is_required")]
    [JsonRequired]
    public bool? IsRequired { get; init; }

    [JsonPropertyName("label")]
    [JsonRequired]
    public string? Label { get; init; }

    [JsonPropertyName("status")]
    [JsonRequired]
    public string Status { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The consent.withdrawn webhook.</summary>
public sealed record ConsentWithdrawnEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public ConsentWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The dsr.assigned webhook.</summary>
public sealed record DsrAssignedEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public DsrWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The dsr.created webhook.</summary>
public sealed record DsrCreatedEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public DsrWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The dsr.overdue webhook.</summary>
public sealed record DsrOverdueEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public DsrWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The dsr.status_changed webhook.</summary>
public sealed record DsrStatusChangedEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public DsrWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The data of a dsr.* webhook. subject and details carry personal data only for an endpoint whose Admin turned it on.</summary>
public sealed record DsrWebhookData
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "assignee_id", "country", "dsr_id", "regulation", "request_id", "request_type", "status", "subject", "subject_email_hash", "submitted_at" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "dsr_id", "request_type" };

    [JsonPropertyName("assignee_id")]
    [JsonRequired]
    public string? AssigneeId { get; init; }

    [JsonPropertyName("country")]
    [JsonRequired]
    public string? Country { get; init; }

    /// <summary>On dsr.overdue.</summary>
    [JsonPropertyName("days_open")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? DaysOpen { get; init; }

    /// <summary>The request details as submitted, with personal data on.</summary>
    [JsonPropertyName("details")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Details { get; init; }

    [JsonPropertyName("dsr_id")]
    [JsonRequired]
    public string DsrId { get; init; } = default!;

    /// <summary>On dsr.overdue.</summary>
    [JsonPropertyName("due_days")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? DueDays { get; init; }

    /// <summary>On dsr.assigned.</summary>
    [JsonPropertyName("previous_assignee_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PreviousAssigneeId { get; init; }

    /// <summary>On dsr.status_changed.</summary>
    [JsonPropertyName("previous_status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PreviousStatus { get; init; }

    [JsonPropertyName("regulation")]
    [JsonRequired]
    public DsrWebhookRegulation? Regulation { get; init; }

    /// <summary>The reference the person was given.</summary>
    [JsonPropertyName("request_id")]
    [JsonRequired]
    public string? RequestId { get; init; }

    [JsonPropertyName("request_type")]
    [JsonRequired]
    public string RequestType { get; init; } = default!;

    [JsonPropertyName("status")]
    [JsonRequired]
    public string? Status { get; init; }

    [JsonPropertyName("subject")]
    [JsonRequired]
    public DsrWebhookSubject? Subject { get; init; }

    [JsonPropertyName("subject_email_hash")]
    [JsonRequired]
    public string? SubjectEmailHash { get; init; }

    /// <summary>Not sent on dsr.overdue.</summary>
    [JsonPropertyName("subject_relationship")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SubjectRelationship { get; init; }

    /// <summary>Not sent on dsr.overdue.</summary>
    [JsonPropertyName("subject_type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SubjectType { get; init; }

    [JsonPropertyName("submitted_at")]
    [JsonRequired]
    public string? SubmittedAt { get; init; }

    /// <summary>Not sent on dsr.overdue.</summary>
    [JsonPropertyName("updated_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UpdatedAt { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>Any dsr.* webhook.</summary>
public sealed record DsrWebhookEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "origin", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public DsrWebhookData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookEventDelivery Delivery { get; init; } = default!;

    /// <summary>The event id; the same on every retry and replay, so a receiver can drop duplicates.</summary>
    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    /// <summary>Where the event was raised: "database" for an event raised when a record changes.</summary>
    [JsonPropertyName("origin")]
    [JsonRequired]
    public string Origin { get; init; } = default!;

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    /// <summary>The event type. Kept a string so a receiver built today still parses an event type added later.</summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    /// <summary>The webhook contract version, a date in YYYY-MM-DD form. A new version is announced when the contract changes.</summary>
    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record DsrWebhookRegulation
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "code", "id" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "code", "id" };

    [JsonPropertyName("code")]
    [JsonRequired]
    public string Code { get; init; } = default!;

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record DsrWebhookSubject
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "email", "first_name", "last_name" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "email", "first_name", "last_name" };

    [JsonPropertyName("email")]
    [JsonRequired]
    public string Email { get; init; } = default!;

    [JsonPropertyName("first_name")]
    [JsonRequired]
    public string FirstName { get; init; } = default!;

    [JsonPropertyName("last_name")]
    [JsonRequired]
    public string LastName { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record InboundEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "event_id", "type" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "event_id", "type" };

    /// <summary>Consent events: consent item ID to true (granted) or false (withdrawn).</summary>
    [JsonPropertyName("decisions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, bool>? Decisions { get; init; }

    /// <summary>Your own ID for the event. A resend with the same ID is not applied twice.</summary>
    [JsonPropertyName("event_id")]
    [JsonRequired]
    public string EventId { get; init; } = default!;

    /// <summary>Consent events: the person, by email or phone number.</summary>
    [JsonPropertyName("identifier")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InboundIdentifier? Identifier { get; init; }

    /// <summary>When it happened in your system. Defaults to now.</summary>
    [JsonPropertyName("occurred_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OccurredAt { get; init; }

    /// <summary>dsr.status_update: the ID ConsentIQ shows for the request, such as DSR-0042.</summary>
    [JsonPropertyName("request_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RequestId { get; init; }

    /// <summary>dsr.status_update: the new status.</summary>
    [JsonPropertyName("status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Status { get; init; }

    /// <summary>The endpoint must be set to accept this type.</summary>
    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;
}

public sealed record InboundIdentifier
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "type", "value" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "type", "value" };

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    [JsonPropertyName("value")]
    [JsonRequired]
    public string Value { get; init; } = default!;
}

public sealed record InboundResponse
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "event_id", "status", "success" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "event_id", "status", "success" };

    [JsonPropertyName("duplicate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Duplicate { get; init; }

    /// <summary>ConsentIQ's ID for the event.</summary>
    [JsonPropertyName("event_id")]
    [JsonRequired]
    public string EventId { get; init; } = default!;

    [JsonPropertyName("status")]
    [JsonRequired]
    public string Status { get; init; } = default!;

    [JsonPropertyName("success")]
    [JsonRequired]
    public bool Success { get; init; }
}

/// <summary>An RFC 9457 problem details body. Its HTTP status always matches errorCode.</summary>
public sealed record Problem
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "detail", "error", "errorCode", "status", "success", "title", "type" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "detail", "error", "errorCode", "status", "success", "title", "type" };

    [JsonPropertyName("code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Code { get; init; }

    /// <summary>What went wrong, in a sentence.</summary>
    [JsonPropertyName("detail")]
    [JsonRequired]
    public string Detail { get; init; } = default!;

    /// <summary>The same text as detail, kept for clients that read it, or an ErrorReason.</summary>
    [JsonPropertyName("error")]
    [JsonRequired]
    public string Error { get; init; } = default!;

    /// <summary>A stable code to branch on.</summary>
    [JsonPropertyName("errorCode")]
    [JsonRequired]
    public string ErrorCode { get; init; } = default!;

    /// <summary>The request field at fault, when there is one.</summary>
    [JsonPropertyName("field")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>The HTTP status code.</summary>
    [JsonPropertyName("status")]
    [JsonRequired]
    public long Status { get; init; }

    [JsonPropertyName("success")]
    [JsonRequired]
    public bool Success { get; init; }

    /// <summary>The HTTP status phrase, for example Not Found.</summary>
    [JsonPropertyName("title")]
    [JsonRequired]
    public string Title { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;
}

public sealed record WebhookDeliveryInfo
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "id", "subscription_id" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "id" };

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    /// <summary>Null when the test is sent before the endpoint is saved.</summary>
    [JsonPropertyName("subscription_id")]
    [JsonRequired]
    public string? SubscriptionId { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>Any webhook, read without knowing its type: the fallback for an event type added after this SDK was built.</summary>
public sealed record WebhookEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "id", "occurred_at", "organization_id", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "id", "occurred_at", "organization_id", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public IReadOnlyDictionary<string, JsonElement> Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WebhookDeliveryInfo? Delivery { get; init; }

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    [JsonPropertyName("origin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Origin { get; init; }

    [JsonPropertyName("sent_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SentAt { get; init; }

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record WebhookEventDelivery
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "id", "subscription_id" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "id", "subscription_id" };

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("subscription_id")]
    [JsonRequired]
    public string SubscriptionId { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

public sealed record WebhookTestData
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "message", "test" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "message", "test" };

    [JsonPropertyName("consent_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConsentMethod { get; init; }

    [JsonPropertyName("consent_record_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConsentRecordId { get; init; }

    [JsonPropertyName("geo_country")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GeoCountry { get; init; }

    [JsonPropertyName("message")]
    [JsonRequired]
    public string Message { get; init; } = default!;

    [JsonPropertyName("regulation_applied")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RegulationApplied { get; init; }

    [JsonPropertyName("subject_email_hash")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SubjectEmailHash { get; init; }

    [JsonPropertyName("subject_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SubjectId { get; init; }

    [JsonPropertyName("test")]
    [JsonRequired]
    public bool Test { get; init; }

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>The webhook.test event, sent on demand to check an endpoint. Nobody subscribes to it.</summary>
public sealed record WebhookTestEvent
{
    /// <summary>The keys this object always has, by their wire names. A required key may still hold null where the field is nullable.</summary>
    public static readonly IReadOnlyList<string> RequiredFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "sent_at", "source", "type", "version" };

    /// <summary>The required keys that are never null, by their wire names: the required fields the spec does not make nullable.</summary>
    public static readonly IReadOnlyList<string> NonNullFields = new[] { "data", "delivery", "id", "occurred_at", "organization_id", "sent_at", "source", "type", "version" };

    [JsonPropertyName("data")]
    [JsonRequired]
    public WebhookTestData Data { get; init; } = default!;

    [JsonPropertyName("delivery")]
    [JsonRequired]
    public WebhookDeliveryInfo Delivery { get; init; } = default!;

    [JsonPropertyName("id")]
    [JsonRequired]
    public string Id { get; init; } = default!;

    [JsonPropertyName("occurred_at")]
    [JsonRequired]
    public string OccurredAt { get; init; } = default!;

    [JsonPropertyName("organization_id")]
    [JsonRequired]
    public string OrganizationId { get; init; } = default!;

    [JsonPropertyName("origin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Origin { get; init; }

    [JsonPropertyName("sent_at")]
    [JsonRequired]
    public string SentAt { get; init; } = default!;

    [JsonPropertyName("source")]
    [JsonRequired]
    public string Source { get; init; } = default!;

    [JsonPropertyName("type")]
    [JsonRequired]
    public string Type { get; init; } = default!;

    [JsonPropertyName("version")]
    [JsonRequired]
    public string Version { get; init; } = default!;

    /// <summary>Fields the spec does not name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}
