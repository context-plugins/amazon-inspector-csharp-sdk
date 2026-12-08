using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Resource
{
    /// <summary>
    /// The type of resource.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the resource.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The partition of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partition")]
    public string? Partition { get; init; }

    /// <summary>
    /// The Amazon Web Services Region the impacted resource is located in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The tags attached to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public ResourceDetails? Details { get; init; }

    /// <summary>
    /// The cloud provider of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// The cloud provider account ID of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerAccountId")]
    public string? ProviderAccountId { get; init; }

    /// <summary>
    /// The cloud provider organization ID of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerOrgId")]
    public string? ProviderOrgId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Resource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Id.ValueEquals(other.Id)
            && Partition.ValueEquals(other.Partition)
            && Region.ValueEquals(other.Region)
            && Tags.ValueEquals(other.Tags)
            && Details.ValueEquals(other.Details)
            && Provider.ValueEquals(other.Provider)
            && ProviderAccountId.ValueEquals(other.ProviderAccountId)
            && ProviderOrgId.ValueEquals(other.ProviderOrgId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Id);
        hash.AddValue(Partition);
        hash.AddValue(Region);
        hash.AddValue(Tags);
        hash.AddValue(Details);
        hash.AddValue(Provider);
        hash.AddValue(ProviderAccountId);
        hash.AddValue(ProviderOrgId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
