using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodesecurityIntegrationUpdateRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the code security integration to update.
    /// </summary>
    [JsonPropertyName("integrationArn")]
    public required string IntegrationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("details")]
    public required UpdateIntegrationDetails Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
