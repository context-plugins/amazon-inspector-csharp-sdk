using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record TelemetryMetadata
{
    /// <summary>
    /// A specific type of behavioral data that is collected by the agent.
    /// </summary>
    [JsonPropertyName("messageType")]
    public required string MessageType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The count of messages that the agent sends to the Amazon Inspector service.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// The data size of messages that the agent sends to the Amazon Inspector service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSize")]
    public int? DataSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
