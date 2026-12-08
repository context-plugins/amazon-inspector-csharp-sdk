using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record GetTelemetryMetadataRequest
{
    /// <summary>
    /// The ARN that specifies the assessment run that has the telemetry data that you want to obtain.
    /// </summary>
    [JsonPropertyName("assessmentRunArn")]
    public required string AssessmentRunArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
