using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodeRepositoryAggregation
{
    /// <summary>
    /// The project names to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectNames")]
    public IReadOnlyList<StringFilter>? ProjectNames { get; init; }

    /// <summary>
    /// The repository provider types to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerTypes")]
    public IReadOnlyList<StringFilter>? ProviderTypes { get; init; }

    /// <summary>
    /// The order to sort results by (ascending or descending) in the code repository aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The value to sort results by in the code repository aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    /// <summary>
    /// The resource IDs to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeRepositoryAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProjectNames.ValueEquals(other.ProjectNames)
            && ProviderTypes.ValueEquals(other.ProviderTypes)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProjectNames);
        hash.AddValue(ProviderTypes);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(ResourceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
