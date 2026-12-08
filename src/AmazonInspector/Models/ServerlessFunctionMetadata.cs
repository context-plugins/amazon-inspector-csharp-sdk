using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ServerlessFunctionMetadata
{
    /// <summary>
    /// The name of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverlessFunctionName")]
    public string? ServerlessFunctionName { get; init; }

    /// <summary>
    /// The runtime of the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    /// <summary>
    /// The tags associated with the serverless function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionTags")]
    public IReadOnlyDictionary<string, string>? FunctionTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerlessFunctionMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerlessFunctionName.ValueEquals(other.ServerlessFunctionName)
            && Runtime.ValueEquals(other.Runtime)
            && FunctionTags.ValueEquals(other.FunctionTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerlessFunctionName);
        hash.AddValue(Runtime);
        hash.AddValue(FunctionTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
