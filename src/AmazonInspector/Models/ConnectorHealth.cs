using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ConnectorHealth
{
    /// <summary>
    /// The health status of the connector.
    /// </summary>
    [JsonPropertyName("connectorStatus")]
    public required ConnectorStatus ConnectorStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the connector health was last checked.
    /// </summary>
    [JsonPropertyName("lastCheckedAt")]
    public required string LastCheckedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message providing additional details about the connector health status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
