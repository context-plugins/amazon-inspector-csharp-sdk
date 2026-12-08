using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Ec2InstanceAggregation
{
    /// <summary>
    /// The AMI IDs associated with the Amazon EC2 instances to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amis")]
    public IReadOnlyList<StringFilter>? Amis { get; init; }

    /// <summary>
    /// The operating system types to aggregate findings for. Valid values must be uppercase and underscore separated, examples are ORACLE_LINUX_7 and ALPINE_LINUX_3_8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystems")]
    public IReadOnlyList<StringFilter>? OperatingSystems { get; init; }

    /// <summary>
    /// The Amazon EC2 instance IDs to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceIds")]
    public IReadOnlyList<StringFilter>? InstanceIds { get; init; }

    /// <summary>
    /// The Amazon EC2 instance tags to aggregate findings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceTags")]
    public IReadOnlyList<MapFilter>? InstanceTags { get; init; }

    /// <summary>
    /// The order to sort results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The value to sort results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2InstanceAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amis.ValueEquals(other.Amis)
            && OperatingSystems.ValueEquals(other.OperatingSystems)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && InstanceTags.ValueEquals(other.InstanceTags)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Amis);
        hash.AddValue(OperatingSystems);
        hash.AddValue(InstanceIds);
        hash.AddValue(InstanceTags);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
