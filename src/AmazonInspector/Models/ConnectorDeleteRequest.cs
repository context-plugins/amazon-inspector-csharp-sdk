using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ConnectorDeleteRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the connector to delete.
    /// </summary>
    [JsonPropertyName("connectorArn")]
    public required string ConnectorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
