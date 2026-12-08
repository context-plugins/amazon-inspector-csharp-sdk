using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ContainerImageAggregation
{
    /// <summary>
    /// The resource IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The image digests to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigests")]
    public IReadOnlyList<StringFilter>? ImageDigests { get; init; }

    /// <summary>
    /// The image repositories to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositories")]
    public IReadOnlyList<StringFilter>? Repositories { get; init; }

    /// <summary>
    /// The image registries to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registries")]
    public IReadOnlyList<StringFilter>? Registries { get; init; }

    /// <summary>
    /// The image architectures to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architectures")]
    public IReadOnlyList<StringFilter>? Architectures { get; init; }

    /// <summary>
    /// The image tags to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<StringFilter>? ImageTags { get; init; }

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
    /// The last in-use timestamps to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public IReadOnlyList<DateFilter>? LastInUseAt { get; init; }

    /// <summary>
    /// The in-use counts to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public IReadOnlyList<NumberFilter>? InUseCount { get; init; }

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

    public virtual bool Equals(ContainerImageAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIds.ValueEquals(other.ResourceIds)
            && ImageDigests.ValueEquals(other.ImageDigests)
            && Repositories.ValueEquals(other.Repositories)
            && Registries.ValueEquals(other.Registries)
            && Architectures.ValueEquals(other.Architectures)
            && ImageTags.ValueEquals(other.ImageTags)
            && CloudProviders.ValueEquals(other.CloudProviders)
            && CloudPartitions.ValueEquals(other.CloudPartitions)
            && CloudRegions.ValueEquals(other.CloudRegions)
            && CloudOrgIds.ValueEquals(other.CloudOrgIds)
            && CloudAccountIds.ValueEquals(other.CloudAccountIds)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIds);
        hash.AddValue(ImageDigests);
        hash.AddValue(Repositories);
        hash.AddValue(Registries);
        hash.AddValue(Architectures);
        hash.AddValue(ImageTags);
        hash.AddValue(CloudProviders);
        hash.AddValue(CloudPartitions);
        hash.AddValue(CloudRegions);
        hash.AddValue(CloudOrgIds);
        hash.AddValue(CloudAccountIds);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
