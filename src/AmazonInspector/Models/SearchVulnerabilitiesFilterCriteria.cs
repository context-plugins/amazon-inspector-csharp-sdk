using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record SearchVulnerabilitiesFilterCriteria
{
    /// <summary>
    /// The IDs for specific vulnerabilities.
    /// </summary>
    [JsonPropertyName("vulnerabilityIds")]
    public required IReadOnlyList<string> VulnerabilityIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchVulnerabilitiesFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VulnerabilityIds.ValueEquals(other.VulnerabilityIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VulnerabilityIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
