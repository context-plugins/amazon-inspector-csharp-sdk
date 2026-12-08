using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record NetworkInterface
{
    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The ID of a subnet associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of a VPC associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The name of a private DNS associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// The private IP address associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// A list of the private IP addresses associated with the network interface. Includes the privateDnsName and privateIpAddress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateIpAddresses")]
    public IReadOnlyList<PrivateIp>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The name of a public DNS associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicDnsName")]
    public string? PublicDnsName { get; init; }

    /// <summary>
    /// The public IP address from which the network interface is reachable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicIp")]
    public string? PublicIp { get; init; }

    /// <summary>
    /// The IP addresses associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv6Addresses")]
    public IReadOnlyList<string>? Ipv6Addresses { get; init; }

    /// <summary>
    /// A list of the security groups associated with the network interface. Includes the groupId and groupName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroups")]
    public IReadOnlyList<SecurityGroup>? SecurityGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && SubnetId.ValueEquals(other.SubnetId)
            && VpcId.ValueEquals(other.VpcId)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && PublicDnsName.ValueEquals(other.PublicDnsName)
            && PublicIp.ValueEquals(other.PublicIp)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcId);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(PublicDnsName);
        hash.AddValue(PublicIp);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(SecurityGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
