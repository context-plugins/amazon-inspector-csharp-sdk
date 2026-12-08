using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AmiConfiguration
{
    /// <summary>
    /// Restricts scanning to AMIs that were last launched within the specified duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastLaunchedWithin")]
    public string? LastLaunchedWithin { get; init; }

    /// <summary>
    /// Restricts scanning to AMIs that were created within the specified duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdWithin")]
    public string? CreatedWithin { get; init; }

    [JsonPropertyName("scanModeConfiguration")]
    public required AmiScanModeConfiguration ScanModeConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
