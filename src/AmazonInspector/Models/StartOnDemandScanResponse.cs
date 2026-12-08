using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record StartOnDemandScanResponse
{
    /// <summary>
    /// The unique identifier assigned to the on-demand scan that was started.
    /// </summary>
    [JsonPropertyName("scanId")]
    public required string ScanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
