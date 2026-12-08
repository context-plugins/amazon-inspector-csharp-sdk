using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CoverageMapFilter
{
    /// <summary>
    /// The operator to compare coverage on.
    /// </summary>
    [JsonPropertyName("comparison")]
    public required string Comparison
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag key associated with the coverage map filter.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag value associated with the coverage map filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
