using System;
using System.Text.Json;
using IQWorks.ConsentIQ.Generated;

namespace IQWorks.ConsentIQ;

/// <summary>
/// A webhook from ConsentIQ whose signature verified. Read <see cref="Type"/>, then the matching event:
/// <see cref="AsConsentEvent"/>, <see cref="AsDsrEvent"/>, <see cref="AsTestEvent"/>, or <see cref="AsEvent"/>
/// for a type added after this SDK was built.
/// </summary>
public sealed class VerifiedWebhook
{
    internal VerifiedWebhook(JsonElement json)
    {
        Json = json;
        Type = json.GetProperty("type").GetString()!;
    }

    /// <summary>The whole event as sent.</summary>
    public JsonElement Json { get; }

    /// <summary>The event type, such as <c>consent.created</c>, <c>dsr.status_changed</c> or <c>webhook.test</c>.</summary>
    public string Type { get; }

    /// <summary>The event's ID. A redelivery keeps it, so use it to ignore an event already handled.</summary>
    public string? Id => Text("id");

    /// <summary>The webhook contract version.</summary>
    public string? Version => Text("version");

    /// <summary>When it happened, as an ISO 8601 timestamp.</summary>
    public string? OccurredAt => Text("occurred_at");

    /// <summary>When this delivery was sent, as an ISO 8601 timestamp.</summary>
    public string? SentAt => Text("sent_at");

    /// <summary>The organization the event belongs to.</summary>
    public string? OrganizationId => Text("organization_id");

    /// <summary>The event's data object.</summary>
    public JsonElement Data => Json.TryGetProperty("data", out var data) ? data : default;

    /// <summary>True for a <c>consent.*</c> event; read it with <see cref="GetConsentData"/>.</summary>
    public bool IsConsentEvent => Type.StartsWith("consent.", StringComparison.Ordinal);

    /// <summary>True for a <c>dsr.*</c> event; read it with <see cref="GetDsrData"/>.</summary>
    public bool IsDsrEvent => Type.StartsWith("dsr.", StringComparison.Ordinal);

    /// <summary>True for the test event ConsentIQ sends from the subscription's page.</summary>
    public bool IsTestEvent => Type == Protocol.WebhookTestEventType;

    /// <summary>The whole event as a consent event, or null when it is not one.</summary>
    /// <exception cref="InvalidOperationException">The event claims a consent type but does not fit it.</exception>
    public ConsentWebhookEvent? AsConsentEvent() => IsConsentEvent ? As<ConsentWebhookEvent>() : null;

    /// <summary>The whole event as a rights request event, or null when it is not one.</summary>
    /// <exception cref="InvalidOperationException">The event claims a rights request type but does not fit it.</exception>
    public DsrWebhookEvent? AsDsrEvent() => IsDsrEvent ? As<DsrWebhookEvent>() : null;

    /// <summary>The whole event as the test event, or null when it is not the test event.</summary>
    /// <exception cref="InvalidOperationException">The event claims the test type but does not fit it.</exception>
    public WebhookTestEvent? AsTestEvent() => IsTestEvent ? As<WebhookTestEvent>() : null;

    /// <summary>The whole event as the generic envelope, whatever its type.</summary>
    /// <exception cref="InvalidOperationException">The event does not fit the envelope.</exception>
    public WebhookEvent AsEvent() => As<WebhookEvent>();

    /// <summary>The data of a consent event, or null when it is not one.</summary>
    public ConsentWebhookData? GetConsentData() => AsConsentEvent()?.Data;

    /// <summary>The data of a rights request event, or null when it is not one.</summary>
    public DsrWebhookData? GetDsrData() => AsDsrEvent()?.Data;

    /// <summary>The whole event read as your own type.</summary>
    /// <typeparam name="T">A type that System.Text.Json can read the event into.</typeparam>
    /// <exception cref="InvalidOperationException">The event does not fit the type.</exception>
    public T As<T>()
    {
        try
        {
            var value = Json.Deserialize<T>(JsonUtil.Options) ?? throw new InvalidOperationException("The event is empty.");
            if (RequiredValues.FindNull(value) is { } nullField)
            {
                throw new InvalidOperationException($"The {Type} event has null in the required field {nullField}.");
            }
            return value;
        }
        catch (JsonException error)
        {
            throw new InvalidOperationException($"The {Type} event does not fit {typeof(T).Name}.", error);
        }
    }

    private string? Text(string name) =>
        Json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
