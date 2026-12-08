using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodeRepositoryOnDemandScan
{
    /// <summary>
    /// The ID of the last commit that was scanned during an on-demand scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScannedCommitId")]
    public string? LastScannedCommitId { get; init; }

    /// <summary>
    /// The timestamp when the last on-demand scan was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScanAt")]
    public DateTimeOffset? LastScanAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanStatus")]
    public ScanStatus? ScanStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
