using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CancelFindingsReportResponse
{
    /// <summary>
    /// The ID of the canceled report.
    /// </summary>
    [JsonPropertyName("reportId")]
    public required string ReportId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
