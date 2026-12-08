using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ServerlessFunction
{
    /// <summary>
    /// The name of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverlessFunctionName")]
    public string? ServerlessFunctionName { get; init; }

    /// <summary>
    /// The runtime of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    /// <summary>
    /// The version of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The code digest of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeDigest")]
    public string? CodeDigest { get; init; }

    /// <summary>
    /// The date and time the serverless function was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedAt")]
    public DateTimeOffset? LastModifiedAt { get; init; }

    /// <summary>
    /// The network ID associated with the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkId")]
    public string? NetworkId { get; init; }

    /// <summary>
    /// The subnet IDs associated with the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The security group IDs associated with the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The execution role of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRole")]
    public string? ExecutionRole { get; init; }

    /// <summary>
    /// The package type of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageType")]
    public string? PackageType { get; init; }

    /// <summary>
    /// The architectures of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architectures")]
    public IReadOnlyList<string>? Architectures { get; init; }

    /// <summary>
    /// The layers of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layers")]
    public IReadOnlyList<string>? Layers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerlessFunction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerlessFunctionName.ValueEquals(other.ServerlessFunctionName)
            && Runtime.ValueEquals(other.Runtime)
            && Version.ValueEquals(other.Version)
            && CodeDigest.ValueEquals(other.CodeDigest)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && NetworkId.ValueEquals(other.NetworkId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && ExecutionRole.ValueEquals(other.ExecutionRole)
            && PackageType.ValueEquals(other.PackageType)
            && Architectures.ValueEquals(other.Architectures)
            && Layers.ValueEquals(other.Layers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerlessFunctionName);
        hash.AddValue(Runtime);
        hash.AddValue(Version);
        hash.AddValue(CodeDigest);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(NetworkId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(ExecutionRole);
        hash.AddValue(PackageType);
        hash.AddValue(Architectures);
        hash.AddValue(Layers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
