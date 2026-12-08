using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CoverageDateFilter
{
    /// <summary>
    /// A timestamp representing the start of the time period to filter results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startInclusive")]
    public DateTimeOffset? StartInclusive { get; init; }

    /// <summary>
    /// A timestamp representing the end of the time period to filter results by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endInclusive")]
    public DateTimeOffset? EndInclusive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
