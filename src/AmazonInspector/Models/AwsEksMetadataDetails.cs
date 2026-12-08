using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEksMetadataDetails
{
    /// <summary>
    /// The namespace for an Amazon EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The list of workloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadInfoList")]
    public IReadOnlyList<AwsEksWorkloadInfo>? WorkloadInfoList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsEksMetadataDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Namespace.ValueEquals(other.Namespace)
            && WorkloadInfoList.ValueEquals(other.WorkloadInfoList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Namespace);
        hash.AddValue(WorkloadInfoList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
