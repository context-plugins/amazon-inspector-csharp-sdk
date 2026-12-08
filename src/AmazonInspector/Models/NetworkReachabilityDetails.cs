using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record NetworkReachabilityDetails
{
    [JsonPropertyName("openPortRange")]
    public required PortRange OpenPortRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol associated with a finding.
    /// </summary>
    [JsonPropertyName("protocol")]
    public required string Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("networkPath")]
    public required NetworkPath NetworkPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
