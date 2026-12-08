using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEcrContainerAggregation
{
    /// <summary>
    /// The container resource IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceIds")]
    public IReadOnlyList<StringFilter>? ResourceIds { get; init; }

    /// <summary>
    /// The image SHA values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageShas")]
    public IReadOnlyList<StringFilter>? ImageShas { get; init; }

    /// <summary>
    /// The container repositories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositories")]
    public IReadOnlyList<StringFilter>? Repositories { get; init; }

    /// <summary>
    /// The architecture of the containers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architectures")]
    public IReadOnlyList<StringFilter>? Architectures { get; init; }

    /// <summary>
    /// The image tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<StringFilter>? ImageTags { get; init; }

    /// <summary>
    /// The sort order (ascending or descending).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; init; }

    /// <summary>
    /// The value to sort by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    /// <summary>
    /// The last time an Amazon ECR image was used in an Amazon ECS task or Amazon EKS pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public IReadOnlyList<DateFilter>? LastInUseAt { get; init; }

    /// <summary>
    /// The number of Amazon ECS tasks or Amazon EKS pods where the Amazon ECR container image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public IReadOnlyList<NumberFilter>? InUseCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsEcrContainerAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIds.ValueEquals(other.ResourceIds)
            && ImageShas.ValueEquals(other.ImageShas)
            && Repositories.ValueEquals(other.Repositories)
            && Architectures.ValueEquals(other.Architectures)
            && ImageTags.ValueEquals(other.ImageTags)
            && SortOrder.ValueEquals(other.SortOrder)
            && SortBy.ValueEquals(other.SortBy)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIds);
        hash.AddValue(ImageShas);
        hash.AddValue(Repositories);
        hash.AddValue(Architectures);
        hash.AddValue(ImageTags);
        hash.AddValue(SortOrder);
        hash.AddValue(SortBy);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
