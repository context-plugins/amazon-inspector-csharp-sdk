using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodesecurityScanConfigurationUpdateRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the scan configuration to update.
    /// </summary>
    [JsonPropertyName("scanConfigurationArn")]
    public required string ScanConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("configuration")]
    public required CodeSecurityScanConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
