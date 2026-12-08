using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ConnectorscanconfigurationUpdateRequest
{
    /// <summary>
    /// The ARN of the Amazon Web Services Config connector.
    /// </summary>
    [JsonPropertyName("awsConfigConnectorArn")]
    public required string AwsConfigConnectorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("scanConfiguration")]
    public required ConnectorScanConfiguration ScanConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
