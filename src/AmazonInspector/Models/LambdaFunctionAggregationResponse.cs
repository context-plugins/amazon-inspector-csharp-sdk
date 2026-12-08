using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record LambdaFunctionAggregationResponse
{
    /// <summary>
    /// The resource IDs included in the aggregation results.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Lambda function names included in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionName")]
    public string? FunctionName { get; init; }

    /// <summary>
    /// The runtimes included in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    /// <summary>
    /// The tags included in the aggregation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaTags")]
    public IReadOnlyDictionary<string, string>? LambdaTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Amazon Web Services Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severityCounts")]
    public SeverityCounts? SeverityCounts { get; init; }

    /// <summary>
    /// The date that the Amazon Web Services Lambda function included in the aggregation results was last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedAt")]
    public DateTimeOffset? LastModifiedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionAggregationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceId.ValueEquals(other.ResourceId)
            && FunctionName.ValueEquals(other.FunctionName)
            && Runtime.ValueEquals(other.Runtime)
            && LambdaTags.ValueEquals(other.LambdaTags)
            && AccountId.ValueEquals(other.AccountId)
            && SeverityCounts.ValueEquals(other.SeverityCounts)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceId);
        hash.AddValue(FunctionName);
        hash.AddValue(Runtime);
        hash.AddValue(LambdaTags);
        hash.AddValue(AccountId);
        hash.AddValue(SeverityCounts);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
