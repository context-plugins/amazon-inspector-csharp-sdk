using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DurationRange
{
    /// <summary>
    /// The minimum value of the duration range. Must be greater than zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minSeconds")]
    public int? MinSeconds { get; init; }

    /// <summary>
    /// The maximum value of the duration range. Must be less than or equal to 604800 seconds (1 week).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSeconds")]
    public int? MaxSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
