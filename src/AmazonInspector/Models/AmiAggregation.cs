using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AmiAggregation
{
    /// <summary>
    /// The IDs of AMIs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amis")]
    public IReadOnlyList<StringFilter>? Amis { get; init; }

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

    /// <summary>
    /// The scan sources to filter the aggregation results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanSources")]
    public IReadOnlyList<string>? ScanSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AmiAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amis.ValueEquals(other.Amis)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && ScanSources.ValueEquals(other.ScanSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Amis);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(ScanSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
