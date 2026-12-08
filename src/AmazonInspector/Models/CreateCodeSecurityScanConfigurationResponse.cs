using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CreateCodeSecurityScanConfigurationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created scan configuration.
    /// </summary>
    [JsonPropertyName("scanConfigurationArn")]
    public required string ScanConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
