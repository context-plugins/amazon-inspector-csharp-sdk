using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ServerlessFunctionAggregation
{
    /// <summary>
    /// The resource IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The function names to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionNames")]
    public IReadOnlyList<StringFilter>? FunctionNames { get; init; }

    /// <summary>
    /// The runtimes to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimes")]
    public IReadOnlyList<StringFilter>? Runtimes { get; init; }

    /// <summary>
    /// The function tags to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionTags")]
    public IReadOnlyList<MapFilter>? FunctionTags { get; init; }

    /// <summary>
    /// The cloud providers to aggregate findings for. Valid values: AWS – Findings from Amazon Web Services resources. AZURE – Findings from Microsoft Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviders")]
    public IReadOnlyList<StringFilter>? CloudProviders { get; init; }

    /// <summary>
    /// The cloud partitions to aggregate findings for. Valid values: aws – Amazon Web Services commercial Regions. aws-cn – Amazon Web Services China Regions. aws-us-gov – Amazon Web Services GovCloud (US) Regions. AzureCloud – Azure commercial Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudPartitions")]
    public IReadOnlyList<StringFilter>? CloudPartitions { get; init; }

    /// <summary>
    /// The cloud regions to aggregate findings for. The value format depends on the cloud provider: An Amazon Web Services Region, such as us-east-1. An Azure region, such as eastus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudRegions")]
    public IReadOnlyList<StringFilter>? CloudRegions { get; init; }

    /// <summary>
    /// The cloud organization IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudOrgIds")]
    public IReadOnlyList<StringFilter>? CloudOrgIds { get; init; }

    /// <summary>
    /// The cloud account IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudAccountIds")]
    public IReadOnlyList<StringFilter>? CloudAccountIds { get; init; }

    /// <summary>
    /// The order to sort results by. Valid values are ASC and DESC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The value to sort results by. Specify a field name from the aggregation response, such as CRITICAL, HIGH, or ALL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerlessFunctionAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIds.ValueEquals(other.ResourceIds)
            && FunctionNames.ValueEquals(other.FunctionNames)
            && Runtimes.ValueEquals(other.Runtimes)
            && FunctionTags.ValueEquals(other.FunctionTags)
            && CloudProviders.ValueEquals(other.CloudProviders)
            && CloudPartitions.ValueEquals(other.CloudPartitions)
            && CloudRegions.ValueEquals(other.CloudRegions)
            && CloudOrgIds.ValueEquals(other.CloudOrgIds)
            && CloudAccountIds.ValueEquals(other.CloudAccountIds)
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
        hash.AddValue(CloudProviders);
        hash.AddValue(CloudPartitions);
        hash.AddValue(CloudRegions);
        hash.AddValue(CloudOrgIds);
        hash.AddValue(CloudAccountIds);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
