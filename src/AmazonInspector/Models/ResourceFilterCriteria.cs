using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ResourceFilterCriteria
{
    /// <summary>
    /// The account IDs used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public IReadOnlyList<ResourceStringFilter>? AccountId { get; init; }

    /// <summary>
    /// The resource IDs used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public IReadOnlyList<ResourceStringFilter>? ResourceId { get; init; }

    /// <summary>
    /// The resource types used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public IReadOnlyList<ResourceStringFilter>? ResourceType { get; init; }

    /// <summary>
    /// The ECR repository names used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrRepositoryName")]
    public IReadOnlyList<ResourceStringFilter>? EcrRepositoryName { get; init; }

    /// <summary>
    /// The Amazon Web Services Lambda function name used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionName")]
    public IReadOnlyList<ResourceStringFilter>? LambdaFunctionName { get; init; }

    /// <summary>
    /// The ECR image tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageTags")]
    public IReadOnlyList<ResourceStringFilter>? EcrImageTags { get; init; }

    /// <summary>
    /// The EC2 instance tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceTags")]
    public IReadOnlyList<ResourceMapFilter>? Ec2InstanceTags { get; init; }

    /// <summary>
    /// The Amazon Web Services Lambda function tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionTags")]
    public IReadOnlyList<ResourceMapFilter>? LambdaFunctionTags { get; init; }

    /// <summary>
    /// The cloud providers used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public IReadOnlyList<ResourceStringFilter>? CloudProvider { get; init; }

    /// <summary>
    /// The cloud provider account IDs used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderAccountId")]
    public IReadOnlyList<ResourceStringFilter>? CloudProviderAccountId { get; init; }

    /// <summary>
    /// The cloud provider organization IDs used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderOrgId")]
    public IReadOnlyList<ResourceStringFilter>? CloudProviderOrgId { get; init; }

    /// <summary>
    /// The cloud provider regions used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderRegion")]
    public IReadOnlyList<ResourceStringFilter>? CloudProviderRegion { get; init; }

    /// <summary>
    /// The cloud VM instance tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudVmInstanceTags")]
    public IReadOnlyList<ResourceMapFilter>? CloudVmInstanceTags { get; init; }

    /// <summary>
    /// The cloud container image tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerImageTags")]
    public IReadOnlyList<ResourceStringFilter>? CloudContainerImageTags { get; init; }

    /// <summary>
    /// The cloud container repository names used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerRepositoryName")]
    public IReadOnlyList<ResourceStringFilter>? CloudContainerRepositoryName { get; init; }

    /// <summary>
    /// The cloud container registry names used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerRegistryName")]
    public IReadOnlyList<ResourceStringFilter>? CloudContainerRegistryName { get; init; }

    /// <summary>
    /// The cloud serverless function names used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionName")]
    public IReadOnlyList<ResourceStringFilter>? CloudServerlessFunctionName { get; init; }

    /// <summary>
    /// The cloud serverless function runtimes used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionRuntime")]
    public IReadOnlyList<ResourceStringFilter>? CloudServerlessFunctionRuntime { get; init; }

    /// <summary>
    /// The cloud serverless function tags used as resource filter criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionTags")]
    public IReadOnlyList<ResourceMapFilter>? CloudServerlessFunctionTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && EcrRepositoryName.ValueEquals(other.EcrRepositoryName)
            && LambdaFunctionName.ValueEquals(other.LambdaFunctionName)
            && EcrImageTags.ValueEquals(other.EcrImageTags)
            && Ec2InstanceTags.ValueEquals(other.Ec2InstanceTags)
            && LambdaFunctionTags.ValueEquals(other.LambdaFunctionTags)
            && CloudProvider.ValueEquals(other.CloudProvider)
            && CloudProviderAccountId.ValueEquals(other.CloudProviderAccountId)
            && CloudProviderOrgId.ValueEquals(other.CloudProviderOrgId)
            && CloudProviderRegion.ValueEquals(other.CloudProviderRegion)
            && CloudVmInstanceTags.ValueEquals(other.CloudVmInstanceTags)
            && CloudContainerImageTags.ValueEquals(other.CloudContainerImageTags)
            && CloudContainerRepositoryName.ValueEquals(other.CloudContainerRepositoryName)
            && CloudContainerRegistryName.ValueEquals(other.CloudContainerRegistryName)
            && CloudServerlessFunctionName.ValueEquals(other.CloudServerlessFunctionName)
            && CloudServerlessFunctionRuntime.ValueEquals(other.CloudServerlessFunctionRuntime)
            && CloudServerlessFunctionTags.ValueEquals(other.CloudServerlessFunctionTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(EcrRepositoryName);
        hash.AddValue(LambdaFunctionName);
        hash.AddValue(EcrImageTags);
        hash.AddValue(Ec2InstanceTags);
        hash.AddValue(LambdaFunctionTags);
        hash.AddValue(CloudProvider);
        hash.AddValue(CloudProviderAccountId);
        hash.AddValue(CloudProviderOrgId);
        hash.AddValue(CloudProviderRegion);
        hash.AddValue(CloudVmInstanceTags);
        hash.AddValue(CloudContainerImageTags);
        hash.AddValue(CloudContainerRepositoryName);
        hash.AddValue(CloudContainerRegistryName);
        hash.AddValue(CloudServerlessFunctionName);
        hash.AddValue(CloudServerlessFunctionRuntime);
        hash.AddValue(CloudServerlessFunctionTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
