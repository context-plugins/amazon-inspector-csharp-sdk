using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Image
{
    /// <summary>
    /// The name of the repository the container image resides in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    /// <summary>
    /// The registry for the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registry")]
    public string? Registry { get; init; }

    /// <summary>
    /// The image tags attached to the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageTags")]
    public IReadOnlyList<string>? ImageTags { get; init; }

    /// <summary>
    /// The image digest of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigest")]
    public string? ImageDigest { get; init; }

    /// <summary>
    /// The date and time the container image was pushed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pushedAt")]
    public DateTimeOffset? PushedAt { get; init; }

    /// <summary>
    /// The architecture of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The author of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public string? Author { get; init; }

    /// <summary>
    /// The number of times the container image is in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inUseCount")]
    public int? InUseCount { get; init; }

    /// <summary>
    /// The last time the container image was in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInUseAt")]
    public DateTimeOffset? LastInUseAt { get; init; }

    /// <summary>
    /// The platform of the container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Image? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RepositoryName.ValueEquals(other.RepositoryName)
            && Registry.ValueEquals(other.Registry)
            && ImageTags.ValueEquals(other.ImageTags)
            && ImageDigest.ValueEquals(other.ImageDigest)
            && PushedAt.ValueEquals(other.PushedAt)
            && Architecture.ValueEquals(other.Architecture)
            && Author.ValueEquals(other.Author)
            && InUseCount.ValueEquals(other.InUseCount)
            && LastInUseAt.ValueEquals(other.LastInUseAt)
            && Platform.ValueEquals(other.Platform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RepositoryName);
        hash.AddValue(Registry);
        hash.AddValue(ImageTags);
        hash.AddValue(ImageDigest);
        hash.AddValue(PushedAt);
        hash.AddValue(Architecture);
        hash.AddValue(Author);
        hash.AddValue(InUseCount);
        hash.AddValue(LastInUseAt);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
