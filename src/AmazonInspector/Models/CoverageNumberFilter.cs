using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CoverageNumberFilter
{
    /// <summary>
    /// The upper inclusive for the coverage number.&amp;gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upperInclusive")]
    public int? UpperInclusive { get; init; }

    /// <summary>
    /// The lower inclusive for the coverage number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lowerInclusive")]
    public int? LowerInclusive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
