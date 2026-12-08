using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DateFilter
{
    /// <summary>
    /// A timestamp representing the start of the time period filtered on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startInclusive")]
    public string? StartInclusive { get; init; }

    /// <summary>
    /// A timestamp representing the end of the time period filtered on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endInclusive")]
    public string? EndInclusive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
