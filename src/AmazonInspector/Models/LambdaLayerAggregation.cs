using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record LambdaLayerAggregation
{
    /// <summary>
    /// The names of the Amazon Web Services Lambda functions associated with the layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionNames")]
    public IReadOnlyList<StringFilter>? FunctionNames { get; init; }

    /// <summary>
    /// The resource IDs for the Amazon Web Services Lambda function layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services Lambda function layer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layerArns")]
    public IReadOnlyList<StringFilter>? LayerArns { get; init; }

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

    public virtual bool Equals(LambdaLayerAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FunctionNames.ValueEquals(other.FunctionNames)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && LayerArns.ValueEquals(other.LayerArns)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FunctionNames);
        hash.AddValue(ResourceIds);
        hash.AddValue(LayerArns);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
