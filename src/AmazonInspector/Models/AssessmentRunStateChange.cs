using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AssessmentRunStateChange
{
    /// <summary>
    /// The last time the assessment run state changed.
    /// </summary>
    [JsonPropertyName("stateChangedAt")]
    public required DateTimeOffset StateChangedAt { get; init; }

    /// <summary>
    /// The assessment run state.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAssessmentRunStateChange State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
