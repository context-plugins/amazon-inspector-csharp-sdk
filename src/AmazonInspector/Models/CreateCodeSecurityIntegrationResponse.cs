using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CreateCodeSecurityIntegrationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created code security integration.
    /// </summary>
    [JsonPropertyName("integrationArn")]
    public required string IntegrationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the code security integration.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusInspector2CodesecurityApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL used to authorize the integration with the repository provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationUrl")]
    public string? AuthorizationUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
