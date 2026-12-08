using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ContainerImageMetadata
{
    /// <summary>
    /// The tags attached to the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<string>? ImageTags { get; init; }

    /// <summary>
    /// The date and time the container image was pulled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imagePulledAt")]
    public DateTimeOffset? ImagePulledAt { get; init; }

    /// <summary>
    /// The last time the container image was in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public DateTimeOffset? LastInUseAt { get; init; }

    /// <summary>
    /// The number of times the container image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public int? InUseCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerImageMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageTags.ValueEquals(other.ImageTags)
            && ImagePulledAt.ValueEquals(other.ImagePulledAt)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageTags);
        hash.AddValue(ImagePulledAt);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
