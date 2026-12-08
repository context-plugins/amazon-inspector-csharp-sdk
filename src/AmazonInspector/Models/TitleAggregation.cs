using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record TitleAggregation
{
    /// <summary>
    /// The finding titles to aggregate on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titles")]
    public IReadOnlyList<StringFilter>? Titles { get; init; }

    /// <summary>
    /// The vulnerability IDs of the findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vulnerabilityIds")]
    public IReadOnlyList<StringFilter>? VulnerabilityIds { get; init; }

    /// <summary>
    /// The resource type to aggregate on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The type of finding to aggregate on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingType")]
    public string? FindingType { get; init; }

    /// <summary>
    /// The order to sort results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The value to sort results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TitleAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Titles.ValueEquals(other.Titles)
            && VulnerabilityIds.ValueEquals(other.VulnerabilityIds)
            && ResourceType.ValueEquals(other.ResourceType)
            && FindingType.ValueEquals(other.FindingType)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Titles);
        hash.AddValue(VulnerabilityIds);
        hash.AddValue(ResourceType);
        hash.AddValue(FindingType);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
