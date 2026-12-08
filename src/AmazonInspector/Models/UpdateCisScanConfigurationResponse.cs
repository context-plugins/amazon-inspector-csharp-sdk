using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record UpdateCisScanConfigurationResponse
{
    /// <summary>
    /// The CIS scan configuration ARN.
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
