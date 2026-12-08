using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ContinuousIntegrationScanConfiguration
{
    /// <summary>
    /// The repository events that trigger continuous integration scans, such as pull requests or commits.
    /// </summary>
    [JsonPropertyName("supportedEvents")]
    public required IReadOnlyList<SupportedEvent> SupportedEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContinuousIntegrationScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportedEvents.ValueEquals(other.SupportedEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportedEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
