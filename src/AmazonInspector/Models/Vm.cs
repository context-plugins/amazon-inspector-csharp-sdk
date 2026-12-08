using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Vm
{
    /// <summary>
    /// The type of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The name of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vmName")]
    public string? VmName { get; init; }

    /// <summary>
    /// The image reference of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vmImageReference")]
    public string? VmImageReference { get; init; }

    /// <summary>
    /// The IPv4 addresses of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV4Addresses")]
    public IReadOnlyList<string>? IpV4Addresses { get; init; }

    /// <summary>
    /// The IPv6 addresses of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV6Addresses")]
    public IReadOnlyList<string>? IpV6Addresses { get; init; }

    /// <summary>
    /// The network ID associated with the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkId")]
    public string? NetworkId { get; init; }

    /// <summary>
    /// The subnet IDs of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The security group IDs associated with the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The date and time the VM instance was launched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchedAt")]
    public DateTimeOffset? LaunchedAt { get; init; }

    /// <summary>
    /// The platform of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The execution role of the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRole")]
    public string? ExecutionRole { get; init; }

    /// <summary>
    /// The key name associated with the VM instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyName")]
    public string? KeyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Vm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && VmName.ValueEquals(other.VmName)
            && VmImageReference.ValueEquals(other.VmImageReference)
            && IpV4Addresses.ValueEquals(other.IpV4Addresses)
            && IpV6Addresses.ValueEquals(other.IpV6Addresses)
            && NetworkId.ValueEquals(other.NetworkId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && LaunchedAt.ValueEquals(other.LaunchedAt)
            && Platform.ValueEquals(other.Platform)
            && ExecutionRole.ValueEquals(other.ExecutionRole)
            && KeyName.ValueEquals(other.KeyName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(VmName);
        hash.AddValue(VmImageReference);
        hash.AddValue(IpV4Addresses);
        hash.AddValue(IpV6Addresses);
        hash.AddValue(NetworkId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(LaunchedAt);
        hash.AddValue(Platform);
        hash.AddValue(ExecutionRole);
        hash.AddValue(KeyName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
