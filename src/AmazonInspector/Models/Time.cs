using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Time
{
    /// <summary>
    /// The time of day in 24-hour format (00:00).
    /// </summary>
    [JsonPropertyName("timeOfDay")]
    public required string TimeOfDay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timezone.
    /// </summary>
    [JsonPropertyName("timezone")]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
