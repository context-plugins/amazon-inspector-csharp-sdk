using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record EcrConfiguration
{
    /// <summary>
    /// The rescan duration configured for image push date.
    /// </summary>
    [JsonPropertyName("rescanDuration")]
    public required string RescanDuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rescan duration configured for image pull date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullDateRescanDuration")]
    public string? PullDateRescanDuration { get; init; }

    /// <summary>
    /// The pull date for the re-scan mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullDateRescanMode")]
    public string? PullDateRescanMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
