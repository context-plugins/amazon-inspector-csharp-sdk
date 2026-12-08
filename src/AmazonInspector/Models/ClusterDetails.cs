using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ClusterDetails
{
    /// <summary>
    /// The last timestamp when Amazon Inspector recorded the image in use in the task or pod in the cluster.
    /// </summary>
    [JsonPropertyName("lastInUse")]
    public required string LastInUse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of tasks or pods where an image was running on the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningUnitCount")]
    public int? RunningUnitCount { get; init; }

    /// <summary>
    /// The number of tasks or pods where an image was stopped on the cluster in the last 24 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedUnitCount")]
    public int? StoppedUnitCount { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("clusterMetadata")]
    public required ClusterMetadata ClusterMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
