using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record PortRange
{
    /// <summary>
    /// The beginning port in a port range.
    /// </summary>
    [JsonPropertyName("begin")]
    public required int Begin { get; init; }

    /// <summary>
    /// The ending port in a port range.
    /// </summary>
    [JsonPropertyName("end")]
    public required int End { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
