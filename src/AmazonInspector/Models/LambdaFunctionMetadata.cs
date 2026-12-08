using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record LambdaFunctionMetadata
{
    /// <summary>
    /// The resource tags on an Amazon Web Services Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionTags")]
    public IReadOnlyDictionary<string, string>? FunctionTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The layers for an Amazon Web Services Lambda function. A Lambda function can have up to five layers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layers")]
    public IReadOnlyList<string>? Layers { get; init; }

    /// <summary>
    /// The name of a function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionName")]
    public string? FunctionName { get; init; }

    /// <summary>
    /// An Amazon Web Services Lambda function's runtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FunctionTags.ValueEquals(other.FunctionTags)
            && Layers.ValueEquals(other.Layers)
            && FunctionName.ValueEquals(other.FunctionName)
            && Runtime.ValueEquals(other.Runtime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FunctionTags);
        hash.AddValue(Layers);
        hash.AddValue(FunctionName);
        hash.AddValue(Runtime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
