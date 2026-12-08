using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CisDateFilter
{
    /// <summary>
    /// The CIS date filter's earliest scan start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("earliestScanStartTime")]
    public string? EarliestScanStartTime { get; init; }

    /// <summary>
    /// The CIS date filter's latest scan start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestScanStartTime")]
    public string? LatestScanStartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
