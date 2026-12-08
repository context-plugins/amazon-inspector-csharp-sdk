using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ListCoverageStatisticsResponse
{
    /// <summary>
    /// An array with the number for each group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countsByGroup")]
    public IReadOnlyList<Counts>? CountsByGroup { get; init; }

    /// <summary>
    /// The total number for all groups.
    /// </summary>
    [JsonPropertyName("totalCounts")]
    public required int TotalCounts { get; init; }

    /// <summary>
    /// A token to use for paginating results that are returned in the response. Set the value of this parameter to null for the first request to a list action. For subsequent calls, use the NextToken value returned from the previous request to continue listing results after the first page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCoverageStatisticsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CountsByGroup.ValueEquals(other.CountsByGroup)
            && TotalCounts.ValueEquals(other.TotalCounts)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CountsByGroup);
        hash.AddValue(TotalCounts);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
