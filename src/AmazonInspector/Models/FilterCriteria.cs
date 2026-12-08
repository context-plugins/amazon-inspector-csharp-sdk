using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record FilterCriteria
{
    /// <summary>
    /// Details on the finding ARNs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingArn")]
    public IReadOnlyList<StringFilter>? FindingArn { get; init; }

    /// <summary>
    /// Details of the Amazon Web Services account IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public IReadOnlyList<StringFilter>? AwsAccountId { get; init; }

    /// <summary>
    /// Details on the finding types used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingType")]
    public IReadOnlyList<StringFilter>? FindingType { get; init; }

    /// <summary>
    /// Details on the severity used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public IReadOnlyList<StringFilter>? Severity { get; init; }

    /// <summary>
    /// Details on the date and time a finding was first seen used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstObservedAt")]
    public IReadOnlyList<DateFilter>? FirstObservedAt { get; init; }

    /// <summary>
    /// Details on the date and time a finding was last seen used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastObservedAt")]
    public IReadOnlyList<DateFilter>? LastObservedAt { get; init; }

    /// <summary>
    /// Details on the date and time a finding was last updated at used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public IReadOnlyList<DateFilter>? UpdatedAt { get; init; }

    /// <summary>
    /// Details on the finding status types used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingStatus")]
    public IReadOnlyList<StringFilter>? FindingStatus { get; init; }

    /// <summary>
    /// Details on the finding title used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public IReadOnlyList<StringFilter>? Title { get; init; }

    /// <summary>
    /// The Amazon Inspector score to filter on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inspectorScore")]
    public IReadOnlyList<NumberFilter>? InspectorScore { get; init; }

    /// <summary>
    /// Details on the resource types used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public IReadOnlyList<StringFilter>? ResourceType { get; init; }

    /// <summary>
    /// Details on the resource IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public IReadOnlyList<StringFilter>? ResourceId { get; init; }

    /// <summary>
    /// Details on the resource tags used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTags")]
    public IReadOnlyList<MapFilter>? ResourceTags { get; init; }

    /// <summary>
    /// Details of the Amazon EC2 instance image IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceImageId")]
    public IReadOnlyList<StringFilter>? Ec2InstanceImageId { get; init; }

    /// <summary>
    /// Details of the Amazon EC2 instance VPC IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceVpcId")]
    public IReadOnlyList<StringFilter>? Ec2InstanceVpcId { get; init; }

    /// <summary>
    /// Details of the Amazon EC2 instance subnet IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceSubnetId")]
    public IReadOnlyList<StringFilter>? Ec2InstanceSubnetId { get; init; }

    /// <summary>
    /// Details on the Amazon ECR image push date and time used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImagePushedAt")]
    public IReadOnlyList<DateFilter>? EcrImagePushedAt { get; init; }

    /// <summary>
    /// Details of the Amazon ECR image architecture types used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageArchitecture")]
    public IReadOnlyList<StringFilter>? EcrImageArchitecture { get; init; }

    /// <summary>
    /// Details on the Amazon ECR registry used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageRegistry")]
    public IReadOnlyList<StringFilter>? EcrImageRegistry { get; init; }

    /// <summary>
    /// Details on the name of the Amazon ECR repository used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageRepositoryName")]
    public IReadOnlyList<StringFilter>? EcrImageRepositoryName { get; init; }

    /// <summary>
    /// The tags attached to the Amazon ECR container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageTags")]
    public IReadOnlyList<StringFilter>? EcrImageTags { get; init; }

    /// <summary>
    /// Details of the Amazon ECR image hashes used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageHash")]
    public IReadOnlyList<StringFilter>? EcrImageHash { get; init; }

    /// <summary>
    /// Filter criteria indicating when an Amazon ECR image was last used in an Amazon ECS cluster task or Amazon EKS cluster pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageLastInUseAt")]
    public IReadOnlyList<DateFilter>? EcrImageLastInUseAt { get; init; }

    /// <summary>
    /// Filter criteria indicating when details for an Amazon ECR image include when an Amazon ECR image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecrImageInUseCount")]
    public IReadOnlyList<NumberFilter>? EcrImageInUseCount { get; init; }

    /// <summary>
    /// Details on the port ranges used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portRange")]
    public IReadOnlyList<PortRangeFilter>? PortRange { get; init; }

    /// <summary>
    /// Details on network protocol used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkProtocol")]
    public IReadOnlyList<StringFilter>? NetworkProtocol { get; init; }

    /// <summary>
    /// Details of the component IDs used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentId")]
    public IReadOnlyList<StringFilter>? ComponentId { get; init; }

    /// <summary>
    /// Details of the component types used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentType")]
    public IReadOnlyList<StringFilter>? ComponentType { get; init; }

    /// <summary>
    /// Details on the vulnerability ID used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vulnerabilityId")]
    public IReadOnlyList<StringFilter>? VulnerabilityId { get; init; }

    /// <summary>
    /// Details on the vulnerability type used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vulnerabilitySource")]
    public IReadOnlyList<StringFilter>? VulnerabilitySource { get; init; }

    /// <summary>
    /// Details on the vendor severity used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorSeverity")]
    public IReadOnlyList<StringFilter>? VendorSeverity { get; init; }

    /// <summary>
    /// Details on the vulnerable packages used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vulnerablePackages")]
    public IReadOnlyList<PackageFilter>? VulnerablePackages { get; init; }

    /// <summary>
    /// Details on the related vulnerabilities used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedVulnerabilities")]
    public IReadOnlyList<StringFilter>? RelatedVulnerabilities { get; init; }

    /// <summary>
    /// Details on whether a fix is available through a version update. This value can be YES, NO, or PARTIAL. A PARTIAL fix means that some, but not all, of the packages identified in the finding have fixes available through updated versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixAvailable")]
    public IReadOnlyList<StringFilter>? FixAvailable { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda functions by the name of the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionName")]
    public IReadOnlyList<StringFilter>? LambdaFunctionName { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda functions by the function's layers. A Lambda function can have up to five layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionLayers")]
    public IReadOnlyList<StringFilter>? LambdaFunctionLayers { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda functions by the runtime environment for the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionRuntime")]
    public IReadOnlyList<StringFilter>? LambdaFunctionRuntime { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda functions by the date and time that a user last updated the configuration, in ISO 8601 format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionLastModifiedAt")]
    public IReadOnlyList<DateFilter>? LambdaFunctionLastModifiedAt { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda functions by execution role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lambdaFunctionExecutionRoleArn")]
    public IReadOnlyList<StringFilter>? LambdaFunctionExecutionRoleArn { get; init; }

    /// <summary>
    /// Filters the list of Amazon Web Services Lambda findings by the availability of exploits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitAvailable")]
    public IReadOnlyList<StringFilter>? ExploitAvailable { get; init; }

    /// <summary>
    /// The name of the detector used to identify a code vulnerability in a Lambda function used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeVulnerabilityDetectorName")]
    public IReadOnlyList<StringFilter>? CodeVulnerabilityDetectorName { get; init; }

    /// <summary>
    /// The detector type tag associated with the vulnerability used to filter findings. Detector tags group related vulnerabilities by common themes or tactics. For a list of available tags by programming language, see Java tags, or Python tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeVulnerabilityDetectorTags")]
    public IReadOnlyList<StringFilter>? CodeVulnerabilityDetectorTags { get; init; }

    /// <summary>
    /// The file path to the file in a Lambda function that contains a code vulnerability used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeVulnerabilityFilePath")]
    public IReadOnlyList<StringFilter>? CodeVulnerabilityFilePath { get; init; }

    /// <summary>
    /// The EPSS score used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epssScore")]
    public IReadOnlyList<NumberFilter>? EpssScore { get; init; }

    /// <summary>
    /// Filter criteria for findings based on the project name in a code repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryProjectName")]
    public IReadOnlyList<StringFilter>? CodeRepositoryProjectName { get; init; }

    /// <summary>
    /// Filter criteria for findings based on the repository provider type (such as GitHub, GitLab, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeRepositoryProviderType")]
    public IReadOnlyList<StringFilter>? CodeRepositoryProviderType { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI) used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineImageId")]
    public IReadOnlyList<StringFilter>? MachineImageId { get; init; }

    /// <summary>
    /// The name of the Amazon Machine Image (AMI) used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineImageName")]
    public IReadOnlyList<StringFilter>? MachineImageName { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Amazon Machine Image (AMI) used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineImageOwnerAccountId")]
    public IReadOnlyList<StringFilter>? MachineImageOwnerAccountId { get; init; }

    /// <summary>
    /// The platform of the Amazon Machine Image (AMI) used to filter findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("machineImagePlatform")]
    public IReadOnlyList<StringFilter>? MachineImagePlatform { get; init; }

    /// <summary>
    /// Filter criteria for the cloud provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProvider")]
    public IReadOnlyList<StringFilter>? CloudProvider { get; init; }

    /// <summary>
    /// Filter criteria for the cloud provider region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderRegion")]
    public IReadOnlyList<StringFilter>? CloudProviderRegion { get; init; }

    /// <summary>
    /// Filter criteria for the cloud provider account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderAccountId")]
    public IReadOnlyList<StringFilter>? CloudProviderAccountId { get; init; }

    /// <summary>
    /// Filter criteria for the cloud provider organization ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudProviderOrgId")]
    public IReadOnlyList<StringFilter>? CloudProviderOrgId { get; init; }

    /// <summary>
    /// Filter criteria for the image reference of a VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudVmImageReference")]
    public IReadOnlyList<StringFilter>? CloudVmImageReference { get; init; }

    /// <summary>
    /// Filter criteria for the network ID of a VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudVmNetworkId")]
    public IReadOnlyList<StringFilter>? CloudVmNetworkId { get; init; }

    /// <summary>
    /// Filter criteria for the subnet IDs of a VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudVmSubnetIds")]
    public IReadOnlyList<StringFilter>? CloudVmSubnetIds { get; init; }

    /// <summary>
    /// Filter criteria for the repository name of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageRepositoryName")]
    public IReadOnlyList<StringFilter>? CloudImageRepositoryName { get; init; }

    /// <summary>
    /// Filter criteria for the registry of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageRegistry")]
    public IReadOnlyList<StringFilter>? CloudImageRegistry { get; init; }

    /// <summary>
    /// Filter criteria for the digest of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageDigest")]
    public IReadOnlyList<StringFilter>? CloudImageDigest { get; init; }

    /// <summary>
    /// Filter criteria for the tags of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageTags")]
    public IReadOnlyList<StringFilter>? CloudImageTags { get; init; }

    /// <summary>
    /// Filter criteria for when a container image was pushed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImagePushedAt")]
    public IReadOnlyList<DateFilter>? CloudImagePushedAt { get; init; }

    /// <summary>
    /// Filter criteria for the architecture of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageArchitecture")]
    public IReadOnlyList<StringFilter>? CloudImageArchitecture { get; init; }

    /// <summary>
    /// Filter criteria for the last time a container image was in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageLastInUseAt")]
    public IReadOnlyList<DateFilter>? CloudImageLastInUseAt { get; init; }

    /// <summary>
    /// Filter criteria for the in-use count of a container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudImageInUseCount")]
    public IReadOnlyList<NumberFilter>? CloudImageInUseCount { get; init; }

    /// <summary>
    /// Filter criteria for the name of a serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionName")]
    public IReadOnlyList<StringFilter>? CloudServerlessFunctionName { get; init; }

    /// <summary>
    /// Filter criteria for the runtime of a serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionRuntime")]
    public IReadOnlyList<StringFilter>? CloudServerlessFunctionRuntime { get; init; }

    /// <summary>
    /// Filter criteria for when a serverless function was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionLastModifiedAt")]
    public IReadOnlyList<DateFilter>? CloudServerlessFunctionLastModifiedAt { get; init; }

    /// <summary>
    /// Filter criteria for the execution role of a serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudServerlessFunctionExecutionRole")]
    public IReadOnlyList<StringFilter>? CloudServerlessFunctionExecutionRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArn.ValueEquals(other.FindingArn)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && FindingType.ValueEquals(other.FindingType)
            && Severity.ValueEquals(other.Severity)
            && FirstObservedAt.ValueEquals(other.FirstObservedAt)
            && LastObservedAt.ValueEquals(other.LastObservedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FindingStatus.ValueEquals(other.FindingStatus)
            && Title.ValueEquals(other.Title)
            && InspectorScore.ValueEquals(other.InspectorScore)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && Ec2InstanceImageId.ValueEquals(other.Ec2InstanceImageId)
            && Ec2InstanceVpcId.ValueEquals(other.Ec2InstanceVpcId)
            && Ec2InstanceSubnetId.ValueEquals(other.Ec2InstanceSubnetId)
            && EcrImagePushedAt.ValueEquals(other.EcrImagePushedAt)
            && EcrImageArchitecture.ValueEquals(other.EcrImageArchitecture)
            && EcrImageRegistry.ValueEquals(other.EcrImageRegistry)
            && EcrImageRepositoryName.ValueEquals(other.EcrImageRepositoryName)
            && EcrImageTags.ValueEquals(other.EcrImageTags)
            && EcrImageHash.ValueEquals(other.EcrImageHash)
            && EcrImageLastInUseAt.ValueEquals(other.EcrImageLastInUseAt)
            && EcrImageInUseCount.ValueEquals(other.EcrImageInUseCount)
            && PortRange.ValueEquals(other.PortRange)
            && NetworkProtocol.ValueEquals(other.NetworkProtocol)
            && ComponentId.ValueEquals(other.ComponentId)
            && ComponentType.ValueEquals(other.ComponentType)
            && VulnerabilityId.ValueEquals(other.VulnerabilityId)
            && VulnerabilitySource.ValueEquals(other.VulnerabilitySource)
            && VendorSeverity.ValueEquals(other.VendorSeverity)
            && VulnerablePackages.ValueEquals(other.VulnerablePackages)
            && RelatedVulnerabilities.ValueEquals(other.RelatedVulnerabilities)
            && FixAvailable.ValueEquals(other.FixAvailable)
            && LambdaFunctionName.ValueEquals(other.LambdaFunctionName)
            && LambdaFunctionLayers.ValueEquals(other.LambdaFunctionLayers)
            && LambdaFunctionRuntime.ValueEquals(other.LambdaFunctionRuntime)
            && LambdaFunctionLastModifiedAt.ValueEquals(other.LambdaFunctionLastModifiedAt)
            && LambdaFunctionExecutionRoleArn.ValueEquals(other.LambdaFunctionExecutionRoleArn)
            && ExploitAvailable.ValueEquals(other.ExploitAvailable)
            && CodeVulnerabilityDetectorName.ValueEquals(other.CodeVulnerabilityDetectorName)
            && CodeVulnerabilityDetectorTags.ValueEquals(other.CodeVulnerabilityDetectorTags)
            && CodeVulnerabilityFilePath.ValueEquals(other.CodeVulnerabilityFilePath)
            && EpssScore.ValueEquals(other.EpssScore)
            && CodeRepositoryProjectName.ValueEquals(other.CodeRepositoryProjectName)
            && CodeRepositoryProviderType.ValueEquals(other.CodeRepositoryProviderType)
            && MachineImageId.ValueEquals(other.MachineImageId)
            && MachineImageName.ValueEquals(other.MachineImageName)
            && MachineImageOwnerAccountId.ValueEquals(other.MachineImageOwnerAccountId)
            && MachineImagePlatform.ValueEquals(other.MachineImagePlatform)
            && CloudProvider.ValueEquals(other.CloudProvider)
            && CloudProviderRegion.ValueEquals(other.CloudProviderRegion)
            && CloudProviderAccountId.ValueEquals(other.CloudProviderAccountId)
            && CloudProviderOrgId.ValueEquals(other.CloudProviderOrgId)
            && CloudVmImageReference.ValueEquals(other.CloudVmImageReference)
            && CloudVmNetworkId.ValueEquals(other.CloudVmNetworkId)
            && CloudVmSubnetIds.ValueEquals(other.CloudVmSubnetIds)
            && CloudImageRepositoryName.ValueEquals(other.CloudImageRepositoryName)
            && CloudImageRegistry.ValueEquals(other.CloudImageRegistry)
            && CloudImageDigest.ValueEquals(other.CloudImageDigest)
            && CloudImageTags.ValueEquals(other.CloudImageTags)
            && CloudImagePushedAt.ValueEquals(other.CloudImagePushedAt)
            && CloudImageArchitecture.ValueEquals(other.CloudImageArchitecture)
            && CloudImageLastInUseAt.ValueEquals(other.CloudImageLastInUseAt)
            && CloudImageInUseCount.ValueEquals(other.CloudImageInUseCount)
            && CloudServerlessFunctionName.ValueEquals(other.CloudServerlessFunctionName)
            && CloudServerlessFunctionRuntime.ValueEquals(other.CloudServerlessFunctionRuntime)
            && CloudServerlessFunctionLastModifiedAt.ValueEquals(other.CloudServerlessFunctionLastModifiedAt)
            && CloudServerlessFunctionExecutionRole.ValueEquals(other.CloudServerlessFunctionExecutionRole)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArn);
        hash.AddValue(AwsAccountId);
        hash.AddValue(FindingType);
        hash.AddValue(Severity);
        hash.AddValue(FirstObservedAt);
        hash.AddValue(LastObservedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FindingStatus);
        hash.AddValue(Title);
        hash.AddValue(InspectorScore);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceTags);
        hash.AddValue(Ec2InstanceImageId);
        hash.AddValue(Ec2InstanceVpcId);
        hash.AddValue(Ec2InstanceSubnetId);
        hash.AddValue(EcrImagePushedAt);
        hash.AddValue(EcrImageArchitecture);
        hash.AddValue(EcrImageRegistry);
        hash.AddValue(EcrImageRepositoryName);
        hash.AddValue(EcrImageTags);
        hash.AddValue(EcrImageHash);
        hash.AddValue(EcrImageLastInUseAt);
        hash.AddValue(EcrImageInUseCount);
        hash.AddValue(PortRange);
        hash.AddValue(NetworkProtocol);
        hash.AddValue(ComponentId);
        hash.AddValue(ComponentType);
        hash.AddValue(VulnerabilityId);
        hash.AddValue(VulnerabilitySource);
        hash.AddValue(VendorSeverity);
        hash.AddValue(VulnerablePackages);
        hash.AddValue(RelatedVulnerabilities);
        hash.AddValue(FixAvailable);
        hash.AddValue(LambdaFunctionName);
        hash.AddValue(LambdaFunctionLayers);
        hash.AddValue(LambdaFunctionRuntime);
        hash.AddValue(LambdaFunctionLastModifiedAt);
        hash.AddValue(LambdaFunctionExecutionRoleArn);
        hash.AddValue(ExploitAvailable);
        hash.AddValue(CodeVulnerabilityDetectorName);
        hash.AddValue(CodeVulnerabilityDetectorTags);
        hash.AddValue(CodeVulnerabilityFilePath);
        hash.AddValue(EpssScore);
        hash.AddValue(CodeRepositoryProjectName);
        hash.AddValue(CodeRepositoryProviderType);
        hash.AddValue(MachineImageId);
        hash.AddValue(MachineImageName);
        hash.AddValue(MachineImageOwnerAccountId);
        hash.AddValue(MachineImagePlatform);
        hash.AddValue(CloudProvider);
        hash.AddValue(CloudProviderRegion);
        hash.AddValue(CloudProviderAccountId);
        hash.AddValue(CloudProviderOrgId);
        hash.AddValue(CloudVmImageReference);
        hash.AddValue(CloudVmNetworkId);
        hash.AddValue(CloudVmSubnetIds);
        hash.AddValue(CloudImageRepositoryName);
        hash.AddValue(CloudImageRegistry);
        hash.AddValue(CloudImageDigest);
        hash.AddValue(CloudImageTags);
        hash.AddValue(CloudImagePushedAt);
        hash.AddValue(CloudImageArchitecture);
        hash.AddValue(CloudImageLastInUseAt);
        hash.AddValue(CloudImageInUseCount);
        hash.AddValue(CloudServerlessFunctionName);
        hash.AddValue(CloudServerlessFunctionRuntime);
        hash.AddValue(CloudServerlessFunctionLastModifiedAt);
        hash.AddValue(CloudServerlessFunctionExecutionRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
