using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CreateConnectorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created connector.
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
