using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AtigData
{
    /// <summary>
    /// The date and time this vulnerability was first observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstSeen")]
    public DateTimeOffset? FirstSeen { get; init; }

    /// <summary>
    /// The date and time this vulnerability was last observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSeen")]
    public DateTimeOffset? LastSeen { get; init; }

    /// <summary>
    /// The commercial sectors this vulnerability targets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    public IReadOnlyList<string>? Targets { get; init; }

    /// <summary>
    /// The MITRE ATT&amp;amp;CK tactics, techniques, and procedures (TTPs) associated with vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttps")]
    public IReadOnlyList<string>? Ttps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AtigData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FirstSeen.ValueEquals(other.FirstSeen)
            && LastSeen.ValueEquals(other.LastSeen)
            && Targets.ValueEquals(other.Targets)
            && Ttps.ValueEquals(other.Ttps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FirstSeen);
        hash.AddValue(LastSeen);
        hash.AddValue(Targets);
        hash.AddValue(Ttps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
