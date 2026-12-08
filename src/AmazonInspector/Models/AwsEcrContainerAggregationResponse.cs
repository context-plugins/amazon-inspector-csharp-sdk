using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEcrContainerAggregationResponse
{
    /// <summary>
    /// The resource ID of the container.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The SHA value of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageSha")]
    public string? ImageSha { get; init; }

    /// <summary>
    /// The container repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    /// <summary>
    /// The architecture of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The container image stags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<string>? ImageTags { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the account that owns the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severityCounts")]
    public SeverityCounts? SeverityCounts { get; init; }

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

    public virtual bool Equals(AwsEcrContainerAggregationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceId.ValueEquals(other.ResourceId)
            && ImageSha.ValueEquals(other.ImageSha)
            && Repository.ValueEquals(other.Repository)
            && Architecture.ValueEquals(other.Architecture)
            && ImageTags.ValueEquals(other.ImageTags)
            && AccountId.ValueEquals(other.AccountId)
            && SeverityCounts.ValueEquals(other.SeverityCounts)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceId);
        hash.AddValue(ImageSha);
        hash.AddValue(Repository);
        hash.AddValue(Architecture);
        hash.AddValue(ImageTags);
        hash.AddValue(AccountId);
        hash.AddValue(SeverityCounts);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
