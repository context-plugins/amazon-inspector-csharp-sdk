using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ContainerImageAggregationResponse
{
    /// <summary>
    /// The resource ID for the container image.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cloud service provider associated with this container image aggregation. Valid values: AWS – Findings from Amazon Web Services resources. AZURE – Findings from Microsoft Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public string? CloudProvider { get; init; }

    /// <summary>
    /// The cloud account ID for the container image aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudAccountId")]
    public string? CloudAccountId { get; init; }

    /// <summary>
    /// The cloud infrastructure partition associated with this container image aggregation. Valid values: aws – Amazon Web Services commercial Regions. aws-cn – Amazon Web Services China Regions. aws-us-gov – Amazon Web Services GovCloud (US) Regions. AzureCloud – Azure commercial Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudPartition")]
    public string? CloudPartition { get; init; }

    /// <summary>
    /// The cloud Region associated with this container image aggregation. The value format depends on the cloud provider: An Amazon Web Services Region, such as us-east-1. An Azure region, such as eastus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudRegion")]
    public string? CloudRegion { get; init; }

    /// <summary>
    /// The cloud organization ID for the container image aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudOrgId")]
    public string? CloudOrgId { get; init; }

    /// <summary>
    /// The image digest for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigest")]
    public string? ImageDigest { get; init; }

    /// <summary>
    /// The repository for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    /// <summary>
    /// The registry for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registry")]
    public string? Registry { get; init; }

    /// <summary>
    /// The architecture of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The image tags attached to the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<string>? ImageTags { get; init; }

    /// <summary>
    /// The account ID associated with the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severityCounts")]
    public SeverityCounts? SeverityCounts { get; init; }

    /// <summary>
    /// The last time the container image was in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public DateTimeOffset? LastInUseAt { get; init; }

    /// <summary>
    /// The number of times the container image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public int? InUseCount { get; init; }

    /// <summary>
    /// The number of active findings with an exploit available for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitAvailableActiveFindingsCount")]
    public int? ExploitAvailableActiveFindingsCount { get; init; }

    /// <summary>
    /// The number of active findings with a fix available for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixAvailableActiveFindingsCount")]
    public int? FixAvailableActiveFindingsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerImageAggregationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceId.ValueEquals(other.ResourceId)
            && CloudProvider.ValueEquals(other.CloudProvider)
            && CloudAccountId.ValueEquals(other.CloudAccountId)
            && CloudPartition.ValueEquals(other.CloudPartition)
            && CloudRegion.ValueEquals(other.CloudRegion)
            && CloudOrgId.ValueEquals(other.CloudOrgId)
            && ImageDigest.ValueEquals(other.ImageDigest)
            && Repository.ValueEquals(other.Repository)
            && Registry.ValueEquals(other.Registry)
            && Architecture.ValueEquals(other.Architecture)
            && ImageTags.ValueEquals(other.ImageTags)
            && AccountId.ValueEquals(other.AccountId)
            && SeverityCounts.ValueEquals(other.SeverityCounts)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && ExploitAvailableActiveFindingsCount.ValueEquals(other.ExploitAvailableActiveFindingsCount)
            && FixAvailableActiveFindingsCount.ValueEquals(other.FixAvailableActiveFindingsCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceId);
        hash.AddValue(CloudProvider);
        hash.AddValue(CloudAccountId);
        hash.AddValue(CloudPartition);
        hash.AddValue(CloudRegion);
        hash.AddValue(CloudOrgId);
        hash.AddValue(ImageDigest);
        hash.AddValue(Repository);
        hash.AddValue(Registry);
        hash.AddValue(Architecture);
        hash.AddValue(ImageTags);
        hash.AddValue(AccountId);
        hash.AddValue(SeverityCounts);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(ExploitAvailableActiveFindingsCount);
        hash.AddValue(FixAvailableActiveFindingsCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
