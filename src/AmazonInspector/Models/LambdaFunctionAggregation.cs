using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record LambdaFunctionAggregation
{
    /// <summary>
    /// The resource IDs to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The Amazon Web Services Lambda function names to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionNames")]
    public IReadOnlyList<StringFilter>? FunctionNames { get; init; }

    /// <summary>
    /// Returns findings aggregated by Amazon Web Services Lambda function runtime environments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimes")]
    public IReadOnlyList<StringFilter>? Runtimes { get; init; }

    /// <summary>
    /// The tags to include in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionTags")]
    public IReadOnlyList<MapFilter>? FunctionTags { get; init; }

    /// <summary>
    /// The order to use for sorting the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The finding severity to use for sorting the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIds.ValueEquals(other.ResourceIds)
            && FunctionNames.ValueEquals(other.FunctionNames)
            && Runtimes.ValueEquals(other.Runtimes)
            && FunctionTags.ValueEquals(other.FunctionTags)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIds);
        hash.AddValue(FunctionNames);
        hash.AddValue(Runtimes);
        hash.AddValue(FunctionTags);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
