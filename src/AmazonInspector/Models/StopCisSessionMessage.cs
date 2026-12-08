using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record StopCisSessionMessage
{
    /// <summary>
    /// The status of the message.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStopCisSessionMessage Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("progress")]
    public required StopCisMessageProgress Progress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computePlatform")]
    public ComputePlatform? ComputePlatform { get; init; }

    /// <summary>
    /// The message benchmark version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("benchmarkVersion")]
    public string? BenchmarkVersion { get; init; }

    /// <summary>
    /// The message benchmark profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("benchmarkProfile")]
    public string? BenchmarkProfile { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
