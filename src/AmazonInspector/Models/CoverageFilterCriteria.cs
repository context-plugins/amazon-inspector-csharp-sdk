using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CoverageFilterCriteria
{
    /// <summary>
    /// The scan status code to filter on. Valid values are: ValidationException, InternalServerException, ResourceNotFoundException, BadRequestException, and ThrottlingException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanStatusCode")]
    public IReadOnlyList<CoverageStringFilter>? ScanStatusCode { get; init; }

    /// <summary>
    /// The scan status reason to filter on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanStatusReason")]
    public IReadOnlyList<CoverageStringFilter>? ScanStatusReason { get; init; }

    /// <summary>
    /// An array of Amazon Web Services account IDs to return coverage statistics for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public IReadOnlyList<CoverageStringFilter>? AccountId { get; init; }

    /// <summary>
    /// An array of Amazon Web Services resource IDs to return coverage statistics for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public IReadOnlyList<CoverageStringFilter>? ResourceId { get; init; }

    /// <summary>
    /// An array of Amazon Web Services resource types to return coverage statistics for. The values can be AWS_EC2_INSTANCE, AWS_LAMBDA_FUNCTION, AWS_ECR_CONTAINER_IMAGE, AWS_ECR_REPOSITORY or AWS_ACCOUNT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public IReadOnlyList<CoverageStringFilter>? ResourceType { get; init; }

    /// <summary>
    /// An array of Amazon Inspector scan types to return coverage statistics for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanType")]
    public IReadOnlyList<CoverageStringFilter>? ScanType { get; init; }

    /// <summary>
    /// The Amazon ECR repository name to filter on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrRepositoryName")]
    public IReadOnlyList<CoverageStringFilter>? EcrRepositoryName { get; init; }

    /// <summary>
    /// The Amazon ECR image tags to filter on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageTags")]
    public IReadOnlyList<CoverageStringFilter>? EcrImageTags { get; init; }

    /// <summary>
    /// The Amazon EC2 instance tags to filter on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceTags")]
    public IReadOnlyList<CoverageMapFilter>? Ec2InstanceTags { get; init; }

    /// <summary>
    /// Returns coverage statistics for Amazon Web Services Lambda functions filtered by function names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionName")]
    public IReadOnlyList<CoverageStringFilter>? LambdaFunctionName { get; init; }

    /// <summary>
    /// Returns coverage statistics for Amazon Web Services Lambda functions filtered by tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionTags")]
    public IReadOnlyList<CoverageMapFilter>? LambdaFunctionTags { get; init; }

    /// <summary>
    /// Returns coverage statistics for Amazon Web Services Lambda functions filtered by runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionRuntime")]
    public IReadOnlyList<CoverageStringFilter>? LambdaFunctionRuntime { get; init; }

    /// <summary>
    /// The machine image tags to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineImageTags")]
    public IReadOnlyList<CoverageMapFilter>? MachineImageTags { get; init; }

    /// <summary>
    /// Filters Amazon Web Services resources based on whether Amazon Inspector has checked them for vulnerabilities within the specified time range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScannedAt")]
    public IReadOnlyList<CoverageDateFilter>? LastScannedAt { get; init; }

    /// <summary>
    /// The filter to search for Amazon EC2 instance coverage by scan mode. Valid values are EC2_SSM_AGENT_BASED, EC2_AGENTLESS, and EC2_INSPECTOR_AGENT_BASED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanMode")]
    public IReadOnlyList<CoverageStringFilter>? ScanMode { get; init; }

    /// <summary>
    /// The date an image was last pulled at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imagePulledAt")]
    public IReadOnlyList<CoverageDateFilter>? ImagePulledAt { get; init; }

    /// <summary>
    /// The Amazon ECR image that was last in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageLastInUseAt")]
    public IReadOnlyList<CoverageDateFilter>? EcrImageLastInUseAt { get; init; }

    /// <summary>
    /// The number of Amazon ECR images in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageInUseCount")]
    public IReadOnlyList<CoverageNumberFilter>? EcrImageInUseCount { get; init; }

    /// <summary>
    /// Filter criteria for code repositories based on project name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryProjectName")]
    public IReadOnlyList<CoverageStringFilter>? CodeRepositoryProjectName { get; init; }

    /// <summary>
    /// Filter criteria for code repositories based on provider type (such as GitHub, GitLab, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryProviderType")]
    public IReadOnlyList<CoverageStringFilter>? CodeRepositoryProviderType { get; init; }

    /// <summary>
    /// Filter criteria for code repositories based on visibility setting (public or private).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryProviderTypeVisibility")]
    public IReadOnlyList<CoverageStringFilter>? CodeRepositoryProviderTypeVisibility { get; init; }

    /// <summary>
    /// Filter criteria for code repositories based on the ID of the last scanned commit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScannedCommitId")]
    public IReadOnlyList<CoverageStringFilter>? LastScannedCommitId { get; init; }

    /// <summary>
    /// The cloud provider to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public IReadOnlyList<CoverageStringFilter>? CloudProvider { get; init; }

    /// <summary>
    /// The cloud provider account ID to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderAccountId")]
    public IReadOnlyList<CoverageStringFilter>? CloudProviderAccountId { get; init; }

    /// <summary>
    /// The cloud provider region to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderRegion")]
    public IReadOnlyList<CoverageStringFilter>? CloudProviderRegion { get; init; }

    /// <summary>
    /// The cloud VM instance tags to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudVmInstanceTags")]
    public IReadOnlyList<CoverageMapFilter>? CloudVmInstanceTags { get; init; }

    /// <summary>
    /// The cloud container image tags to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerImageTags")]
    public IReadOnlyList<CoverageStringFilter>? CloudContainerImageTags { get; init; }

    /// <summary>
    /// The cloud container repository name to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerRepositoryName")]
    public IReadOnlyList<CoverageStringFilter>? CloudContainerRepositoryName { get; init; }

    /// <summary>
    /// The cloud container registry name to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudContainerRegistryName")]
    public IReadOnlyList<CoverageStringFilter>? CloudContainerRegistryName { get; init; }

    /// <summary>
    /// The cloud serverless function name to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionName")]
    public IReadOnlyList<CoverageStringFilter>? CloudServerlessFunctionName { get; init; }

    /// <summary>
    /// The cloud serverless function runtime to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionRuntime")]
    public IReadOnlyList<CoverageStringFilter>? CloudServerlessFunctionRuntime { get; init; }

    /// <summary>
    /// The cloud serverless function tags to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionTags")]
    public IReadOnlyList<CoverageMapFilter>? CloudServerlessFunctionTags { get; init; }

    /// <summary>
    /// The cloud provider organization ID to filter coverage results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderOrgId")]
    public IReadOnlyList<CoverageStringFilter>? CloudProviderOrgId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoverageFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanStatusCode.ValueEquals(other.ScanStatusCode)
            && ScanStatusReason.ValueEquals(other.ScanStatusReason)
            && AccountId.ValueEquals(other.AccountId)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && ScanType.ValueEquals(other.ScanType)
            && EcrRepositoryName.ValueEquals(other.EcrRepositoryName)
            && EcrImageTags.ValueEquals(other.EcrImageTags)
            && Ec2InstanceTags.ValueEquals(other.Ec2InstanceTags)
            && LambdaFunctionName.ValueEquals(other.LambdaFunctionName)
            && LambdaFunctionTags.ValueEquals(other.LambdaFunctionTags)
            && LambdaFunctionRuntime.ValueEquals(other.LambdaFunctionRuntime)
            && MachineImageTags.ValueEquals(other.MachineImageTags)
            && LastScannedAt.ValueEquals(other.LastScannedAt)
            && ScanMode.ValueEquals(other.ScanMode)
            && ImagePulledAt.ValueEquals(other.ImagePulledAt)
            && EcrImageLastInUseAt.ValueEquals(other.EcrImageLastInUseAt)
            && EcrImageInUseCount.ValueEquals(other.EcrImageInUseCount)
            && CodeRepositoryProjectName.ValueEquals(other.CodeRepositoryProjectName)
            && CodeRepositoryProviderType.ValueEquals(other.CodeRepositoryProviderType)
            && CodeRepositoryProviderTypeVisibility.ValueEquals(other.CodeRepositoryProviderTypeVisibility)
            && LastScannedCommitId.ValueEquals(other.LastScannedCommitId)
            && CloudProvider.ValueEquals(other.CloudProvider)
            && CloudProviderAccountId.ValueEquals(other.CloudProviderAccountId)
            && CloudProviderRegion.ValueEquals(other.CloudProviderRegion)
            && CloudVmInstanceTags.ValueEquals(other.CloudVmInstanceTags)
            && CloudContainerImageTags.ValueEquals(other.CloudContainerImageTags)
            && CloudContainerRepositoryName.ValueEquals(other.CloudContainerRepositoryName)
            && CloudContainerRegistryName.ValueEquals(other.CloudContainerRegistryName)
            && CloudServerlessFunctionName.ValueEquals(other.CloudServerlessFunctionName)
            && CloudServerlessFunctionRuntime.ValueEquals(other.CloudServerlessFunctionRuntime)
            && CloudServerlessFunctionTags.ValueEquals(other.CloudServerlessFunctionTags)
            && CloudProviderOrgId.ValueEquals(other.CloudProviderOrgId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanStatusCode);
        hash.AddValue(ScanStatusReason);
        hash.AddValue(AccountId);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(ScanType);
        hash.AddValue(EcrRepositoryName);
        hash.AddValue(EcrImageTags);
        hash.AddValue(Ec2InstanceTags);
        hash.AddValue(LambdaFunctionName);
        hash.AddValue(LambdaFunctionTags);
        hash.AddValue(LambdaFunctionRuntime);
        hash.AddValue(MachineImageTags);
        hash.AddValue(LastScannedAt);
        hash.AddValue(ScanMode);
        hash.AddValue(ImagePulledAt);
        hash.AddValue(EcrImageLastInUseAt);
        hash.AddValue(EcrImageInUseCount);
        hash.AddValue(CodeRepositoryProjectName);
        hash.AddValue(CodeRepositoryProviderType);
        hash.AddValue(CodeRepositoryProviderTypeVisibility);
        hash.AddValue(LastScannedCommitId);
        hash.AddValue(CloudProvider);
        hash.AddValue(CloudProviderAccountId);
        hash.AddValue(CloudProviderRegion);
        hash.AddValue(CloudVmInstanceTags);
        hash.AddValue(CloudContainerImageTags);
        hash.AddValue(CloudContainerRepositoryName);
        hash.AddValue(CloudContainerRegistryName);
        hash.AddValue(CloudServerlessFunctionName);
        hash.AddValue(CloudServerlessFunctionRuntime);
        hash.AddValue(CloudServerlessFunctionTags);
        hash.AddValue(CloudProviderOrgId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
