using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record EcrContainerImageMetadata
{
    /// <summary>
    /// Tags associated with the Amazon ECR image metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// The date an image was last pulled at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imagePulledAt")]
    public DateTimeOffset? ImagePulledAt { get; init; }

    /// <summary>
    /// The last time an Amazon ECR image was used in an Amazon ECS task or Amazon EKS pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public DateTimeOffset? LastInUseAt { get; init; }

    /// <summary>
    /// The number of Amazon ECS tasks or Amazon EKS pods where the Amazon ECR container image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public int? InUseCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcrContainerImageMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tags.ValueEquals(other.Tags)
            && ImagePulledAt.ValueEquals(other.ImagePulledAt)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tags);
        hash.AddValue(ImagePulledAt);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
