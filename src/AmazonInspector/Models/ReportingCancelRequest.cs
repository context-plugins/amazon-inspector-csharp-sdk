using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ReportingCancelRequest
{
    /// <summary>
    /// The ID of the report to be canceled.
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
