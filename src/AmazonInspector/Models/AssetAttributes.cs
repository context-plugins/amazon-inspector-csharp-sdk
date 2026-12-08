using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AssetAttributes
{
    /// <summary>
    /// The schema version of this data type.
    /// </summary>
    [JsonPropertyName("schemaVersion")]
    public required int SchemaVersion { get; init; }

    /// <summary>
    /// The ID of the agent that is installed on the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentId")]
    public string? AgentId { get; init; }

    /// <summary>
    /// The Auto Scaling group of the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroup")]
    public string? AutoScalingGroup { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI) that is installed on the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amiId")]
    public string? AmiId { get; init; }

    /// <summary>
    /// The hostname of the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// The list of IP v4 addresses of the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv4Addresses")]
    public IReadOnlyList<string>? Ipv4Addresses { get; init; }

    /// <summary>
    /// The tags related to the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// An array of the network interfaces interacting with the EC2 instance where the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaces")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SchemaVersion.ValueEquals(other.SchemaVersion)
            && AgentId.ValueEquals(other.AgentId)
            && AutoScalingGroup.ValueEquals(other.AutoScalingGroup)
            && AmiId.ValueEquals(other.AmiId)
            && Hostname.ValueEquals(other.Hostname)
            && Ipv4Addresses.ValueEquals(other.Ipv4Addresses)
            && Tags.ValueEquals(other.Tags)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SchemaVersion);
        hash.AddValue(AgentId);
        hash.AddValue(AutoScalingGroup);
        hash.AddValue(AmiId);
        hash.AddValue(Hostname);
        hash.AddValue(Ipv4Addresses);
        hash.AddValue(Tags);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
