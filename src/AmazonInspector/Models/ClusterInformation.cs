using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ClusterInformation
{
    /// <summary>
    /// The cluster ARN.
    /// </summary>
    [JsonPropertyName("clusterArn")]
    public required string ClusterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details about the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterDetails")]
    public IReadOnlyList<ClusterDetails>? ClusterDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterArn.ValueEquals(other.ClusterArn)
            && ClusterDetails.ValueEquals(other.ClusterDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterArn);
        hash.AddValue(ClusterDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
