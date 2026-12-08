using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record GetCisScanReportResponse
{
    /// <summary>
    /// The URL where a PDF or CSV of the CIS scan report can be downloaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// The status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetCisScanReportResponse? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
