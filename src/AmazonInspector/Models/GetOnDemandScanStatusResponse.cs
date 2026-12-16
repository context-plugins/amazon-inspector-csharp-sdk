using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record GetOnDemandScanStatusResponse
{
    /// <summary>
    /// The unique identifier of the on-demand scan.
    /// </summary>
    [JsonPropertyName("scanId")]
    public required string ScanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the resource that was scanned.
    /// </summary>
    [JsonPropertyName("resourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the resource that was scanned.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("resourceType")]
    public string ResourceType { get; private init; } = "AMI";

    /// <summary>
    /// The current status of the on-demand scan.
    /// </summary>
    [JsonPropertyName("scanStatus")]
    public required ScanStatusInspector2OndemandApi ScanStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason associated with the current on-demand scan status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanStatusReason")]
    public ScanStatusReason? ScanStatusReason { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 format, when the on-demand scan started.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required string StartedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 format, when the on-demand scan completed. This field is absent if the scan has not completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
