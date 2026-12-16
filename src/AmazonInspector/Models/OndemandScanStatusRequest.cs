using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record OndemandScanStatusRequest
{
    /// <summary>
    /// The ID of the resource whose on-demand scan status is being requested.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the on-demand scan whose status is being requested.
    /// </summary>
    [JsonPropertyName("scanId")]
    public required string ScanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the resource whose on-demand scan status is being requested.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("resourceType")]
    public string ResourceType { get; private init; } = "AMI";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
