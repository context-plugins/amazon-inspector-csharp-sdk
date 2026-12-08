using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsLambdaFunctionDetails
{
    /// <summary>
    /// The name of the Amazon Web Services Lambda function.
    /// </summary>
    [JsonPropertyName("functionName")]
    public required string FunctionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The runtime environment for the Amazon Web Services Lambda function.
    /// </summary>
    [JsonPropertyName("runtime")]
    public required string Runtime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SHA256 hash of the Amazon Web Services Lambda function's deployment package.
    /// </summary>
    [JsonPropertyName("codeSha256")]
    public required string CodeSha256
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the Amazon Web Services Lambda function.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Lambda function's execution role.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Lambda function's layers. A Lambda function can have up to five layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layers")]
    public IReadOnlyList<string>? Layers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public LambdaVpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// The type of deployment package. Set to Image for container image and set Zip for .zip file archive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageType")]
    public string? PackageType { get; init; }

    /// <summary>
    /// The instruction set architecture that the Amazon Web Services Lambda function supports. Architecture is a string array with one of the valid values. The default architecture value is x86_64.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architectures")]
    public IReadOnlyList<string>? Architectures { get; init; }

    /// <summary>
    /// The date and time that a user last updated the configuration, in ISO 8601 format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedAt")]
    public string? LastModifiedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsLambdaFunctionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FunctionName.ValueEquals(other.FunctionName)
            && Runtime.ValueEquals(other.Runtime)
            && CodeSha256.ValueEquals(other.CodeSha256)
            && Version.ValueEquals(other.Version)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Layers.ValueEquals(other.Layers)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && PackageType.ValueEquals(other.PackageType)
            && Architectures.ValueEquals(other.Architectures)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FunctionName);
        hash.AddValue(Runtime);
        hash.AddValue(CodeSha256);
        hash.AddValue(Version);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Layers);
        hash.AddValue(VpcConfig);
        hash.AddValue(PackageType);
        hash.AddValue(Architectures);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
