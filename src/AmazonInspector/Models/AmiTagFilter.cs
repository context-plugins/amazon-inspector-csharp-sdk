using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AmiTagFilter
{
    /// <summary>
    /// The tag key to match against an AMI's tags.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag value to match against an AMI's tags. If omitted, the filter matches on the tag key alone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
