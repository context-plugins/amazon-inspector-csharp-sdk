using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEc2InstanceDetails
{
    /// <summary>
    /// The type of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The image ID of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The IPv4 addresses of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV4Addresses")]
    public IReadOnlyList<string>? IpV4Addresses { get; init; }

    /// <summary>
    /// The IPv6 addresses of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipV6Addresses")]
    public IReadOnlyList<string>? IpV6Addresses { get; init; }

    /// <summary>
    /// The name of the key pair used to launch the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyName")]
    public string? KeyName { get; init; }

    /// <summary>
    /// The IAM instance profile ARN of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamInstanceProfileArn")]
    public string? IamInstanceProfileArn { get; init; }

    /// <summary>
    /// The VPC ID of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The subnet ID of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The date and time the Amazon EC2 instance was launched at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchedAt")]
    public DateTimeOffset? LaunchedAt { get; init; }

    /// <summary>
    /// The platform of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsEc2InstanceDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && ImageId.ValueEquals(other.ImageId)
            && IpV4Addresses.ValueEquals(other.IpV4Addresses)
            && IpV6Addresses.ValueEquals(other.IpV6Addresses)
            && KeyName.ValueEquals(other.KeyName)
            && IamInstanceProfileArn.ValueEquals(other.IamInstanceProfileArn)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && LaunchedAt.ValueEquals(other.LaunchedAt)
            && Platform.ValueEquals(other.Platform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(ImageId);
        hash.AddValue(IpV4Addresses);
        hash.AddValue(IpV6Addresses);
        hash.AddValue(KeyName);
        hash.AddValue(IamInstanceProfileArn);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(LaunchedAt);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
