using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ImageLayerAggregation
{
    /// <summary>
    /// The repository associated with the container image hosting the layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositories")]
    public IReadOnlyList<StringFilter>? Repositories { get; init; }

    /// <summary>
    /// The ID of the container image layer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The hashes associated with the layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layerHashes")]
    public IReadOnlyList<StringFilter>? LayerHashes { get; init; }

    /// <summary>
    /// The cloud providers to aggregate findings for. Valid values: AWS – Findings from Amazon Web Services resources. AZURE – Findings from Microsoft Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviders")]
    public IReadOnlyList<StringFilter>? CloudProviders { get; init; }

    /// <summary>
    /// The cloud account IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudAccountIds")]
    public IReadOnlyList<StringFilter>? CloudAccountIds { get; init; }

    /// <summary>
    /// The cloud organization IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudOrgIds")]
    public IReadOnlyList<StringFilter>? CloudOrgIds { get; init; }

    /// <summary>
    /// The cloud regions to aggregate findings for. The value format depends on the cloud provider: An Amazon Web Services Region, such as us-east-1. An Azure region, such as eastus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudRegions")]
    public IReadOnlyList<StringFilter>? CloudRegions { get; init; }

    /// <summary>
    /// The cloud partitions to aggregate findings for. Valid values: aws – Amazon Web Services commercial Regions. aws-cn – Amazon Web Services China Regions. aws-us-gov – Amazon Web Services GovCloud (US) Regions. AzureCloud – Azure commercial Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudPartitions")]
    public IReadOnlyList<StringFilter>? CloudPartitions { get; init; }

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

    public virtual bool Equals(ImageLayerAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Repositories.ValueEquals(other.Repositories)
            && ResourceIds.ValueEquals(other.ResourceIds)
            && LayerHashes.ValueEquals(other.LayerHashes)
            && CloudProviders.ValueEquals(other.CloudProviders)
            && CloudAccountIds.ValueEquals(other.CloudAccountIds)
            && CloudOrgIds.ValueEquals(other.CloudOrgIds)
            && CloudRegions.ValueEquals(other.CloudRegions)
            && CloudPartitions.ValueEquals(other.CloudPartitions)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Repositories);
        hash.AddValue(ResourceIds);
        hash.AddValue(LayerHashes);
        hash.AddValue(CloudProviders);
        hash.AddValue(CloudAccountIds);
        hash.AddValue(CloudOrgIds);
        hash.AddValue(CloudRegions);
        hash.AddValue(CloudPartitions);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
