using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record VmInstanceAggregationResponse
{
    /// <summary>
    /// The resource ID for the VM instance.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cloud service provider associated with this VM instance aggregation. Valid values: AWS – Findings from Amazon Web Services resources. AZURE – Findings from Microsoft Azure resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public string? CloudProvider { get; init; }

    /// <summary>
    /// The cloud account ID for the VM instance aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudAccountId")]
    public string? CloudAccountId { get; init; }

    /// <summary>
    /// The cloud infrastructure partition associated with this VM instance aggregation. Valid values: aws – Amazon Web Services commercial Regions. aws-cn – Amazon Web Services China Regions. aws-us-gov – Amazon Web Services GovCloud (US) Regions. AzureCloud – Azure commercial Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudPartition")]
    public string? CloudPartition { get; init; }

    /// <summary>
    /// The cloud Region associated with this VM instance aggregation. The value format depends on the cloud provider: An Amazon Web Services Region, such as us-east-1. An Azure region, such as eastus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudRegion")]
    public string? CloudRegion { get; init; }

    /// <summary>
    /// The cloud organization ID for the VM instance aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudOrgId")]
    public string? CloudOrgId { get; init; }

    /// <summary>
    /// The VM image reference for the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vmImageReference")]
    public string? VmImageReference { get; init; }

    /// <summary>
    /// The operating system of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystem")]
    public string? OperatingSystem { get; init; }

    /// <summary>
    /// The tags attached to the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The account ID associated with the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severityCounts")]
    public SeverityCounts? SeverityCounts { get; init; }

    /// <summary>
    /// The number of network findings for the VM instance. This field applies only to Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkFindings")]
    public int? NetworkFindings { get; init; }

    /// <summary>
    /// The number of active findings with an exploit available for the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitAvailableActiveFindingsCount")]
    public int? ExploitAvailableActiveFindingsCount { get; init; }

    /// <summary>
    /// The number of active findings with a fix available for the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixAvailableActiveFindingsCount")]
    public int? FixAvailableActiveFindingsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VmInstanceAggregationResponse? other)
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
            && VmImageReference.ValueEquals(other.VmImageReference)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && Tags.ValueEquals(other.Tags)
            && AccountId.ValueEquals(other.AccountId)
            && SeverityCounts.ValueEquals(other.SeverityCounts)
            && NetworkFindings.ValueEquals(other.NetworkFindings)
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
        hash.AddValue(VmImageReference);
        hash.AddValue(OperatingSystem);
        hash.AddValue(Tags);
        hash.AddValue(AccountId);
        hash.AddValue(SeverityCounts);
        hash.AddValue(NetworkFindings);
        hash.AddValue(ExploitAvailableActiveFindingsCount);
        hash.AddValue(FixAvailableActiveFindingsCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
