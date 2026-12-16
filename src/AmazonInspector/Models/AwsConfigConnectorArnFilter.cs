using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AwsConfigConnectorArnFilter
{
    /// <summary>
    /// The comparison operator for the Amazon Web Services Config connector ARN filter.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("comparison")]
    public string Comparison { get; private init; } = "EQUALS";

    /// <summary>
    /// The Amazon Web Services Config connector ARN value to filter by.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
