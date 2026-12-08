using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsEcrContainerImageDetails
{
    /// <summary>
    /// The name of the repository the Amazon ECR container image resides in.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The image tags attached to the Amazon ECR container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<string>? ImageTags { get; init; }

    /// <summary>
    /// The date and time the Amazon ECR container image was pushed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pushedAt")]
    public DateTimeOffset? PushedAt { get; init; }

    /// <summary>
    /// The image author of the Amazon ECR container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>
    /// The architecture of the Amazon ECR container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The image hash of the Amazon ECR container image.
    /// </summary>
    [JsonPropertyName("imageHash")]
    public required string ImageHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The registry for the Amazon ECR container image.
    /// </summary>
    [JsonPropertyName("registry")]
    public required string Registry
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The platform of the Amazon ECR container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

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

    public virtual bool Equals(AwsEcrContainerImageDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RepositoryName.ValueEquals(other.RepositoryName)
            && ImageTags.ValueEquals(other.ImageTags)
            && PushedAt.ValueEquals(other.PushedAt)
            && Author.ValueEquals(other.Author)
            && Architecture.ValueEquals(other.Architecture)
            && ImageHash.ValueEquals(other.ImageHash)
            && Registry.ValueEquals(other.Registry)
            && Platform.ValueEquals(other.Platform)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && InUseCount.ValueEquals(other.InUseCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RepositoryName);
        hash.AddValue(ImageTags);
        hash.AddValue(PushedAt);
        hash.AddValue(Author);
        hash.AddValue(Architecture);
        hash.AddValue(ImageHash);
        hash.AddValue(Registry);
        hash.AddValue(Platform);
        hash.AddValue(LastInUseAt);
        hash.AddValue(InUseCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
