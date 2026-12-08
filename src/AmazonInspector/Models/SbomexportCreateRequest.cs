using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record SbomexportCreateRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceFilterCriteria")]
    public ResourceFilterCriteria? ResourceFilterCriteria { get; init; }

    /// <summary>
    /// The output format for the software bill of materials (SBOM) report.
    /// </summary>
    [JsonPropertyName("reportFormat")]
    public required string ReportFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("s3Destination")]
    public required Destination S3Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
