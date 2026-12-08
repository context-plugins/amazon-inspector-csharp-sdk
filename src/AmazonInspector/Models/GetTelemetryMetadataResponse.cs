using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record GetTelemetryMetadataResponse
{
    /// <summary>
    /// Telemetry details.
    /// </summary>
    [JsonPropertyName("telemetryMetadata")]
    public required IReadOnlyList<TelemetryMetadata> TelemetryMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTelemetryMetadataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TelemetryMetadata.ValueEquals(other.TelemetryMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TelemetryMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
