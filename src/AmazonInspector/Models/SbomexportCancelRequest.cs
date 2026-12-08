using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record SbomexportCancelRequest
{
    /// <summary>
    /// The report ID of the SBOM export to cancel.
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
