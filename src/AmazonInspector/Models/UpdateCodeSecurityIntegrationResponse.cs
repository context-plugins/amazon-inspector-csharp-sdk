using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record UpdateCodeSecurityIntegrationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the updated code security integration.
    /// </summary>
    [JsonPropertyName("integrationArn")]
    public required string IntegrationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the updated code security integration.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateCodeSecurityIntegrationResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
