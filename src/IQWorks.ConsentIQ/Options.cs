using System;

namespace IQWorks.ConsentIQ;

/// <summary>Timeout and retry settings shared by <see cref="ConsentIQClient"/> and <see cref="InboundWebhook"/>.</summary>
public abstract class ConsentIQHttpOptions
{
    /// <summary>The timeout for each attempt. Defaults to 10 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>Retries after the first attempt. Defaults to 3.</summary>
    public int Retries { get; set; } = 3;

    /// <summary>The first backoff, doubled each retry. Defaults to 500 milliseconds.</summary>
    public TimeSpan BaseDelay { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>The ceiling on any one wait, including a server's Retry-After. Defaults to 30 seconds.</summary>
    public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(30);

    internal void ValidateHttp()
    {
        if (Timeout <= TimeSpan.Zero && Timeout != System.Threading.Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentOutOfRangeException(nameof(Timeout), Timeout, "Timeout must be positive.");
        }
        if (Retries < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Retries), Retries, "Retries cannot be negative.");
        }
        if (BaseDelay < TimeSpan.Zero || MaxDelay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(BaseDelay), "BaseDelay and MaxDelay cannot be negative.");
        }
    }
}

/// <summary>Settings for <see cref="ConsentIQClient"/>.</summary>
public sealed class ConsentIQOptions : ConsentIQHttpOptions
{
    /// <summary>The ConsentIQ host your properties live on, as the integration guide shows it, such as https://consent.iqworks.ai.</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>A server API key (iqk_...) from the property's Credentials. Needed to record consent.</summary>
    public string? ApiKey { get; set; }

    /// <summary>The property's identity secret. Needed for <see cref="ConsentsResource.StatusAsync"/> unless you pass an identity token.</summary>
    public string? IdentitySecret { get; set; }
}

/// <summary>Settings for <see cref="InboundWebhook"/>.</summary>
public sealed class InboundWebhookOptions : ConsentIQHttpOptions
{
    /// <summary>The endpoint URL from Settings &gt; Inbound webhooks in ConsentIQ.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>The endpoint's signing secret, shown once when it was created.</summary>
    public string Secret { get; set; } = string.Empty;
}
