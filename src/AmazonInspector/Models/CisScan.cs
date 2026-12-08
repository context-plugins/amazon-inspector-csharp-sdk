using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScan
{
    /// <summary>
    /// The CIS scan's ARN.
    /// </summary>
    [JsonPropertyName("scanArn")]
    public required string ScanArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIS scan's configuration ARN.
    /// </summary>
    [JsonPropertyName("scanConfigurationArn")]
    public required string ScanConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIS scan's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The the name of the scan configuration that's associated with this scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanName")]
    public string? ScanName { get; init; }

    /// <summary>
    /// The CIS scan's date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanDate")]
    public string? ScanDate { get; init; }

    /// <summary>
    /// The CIS scan's failed checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedChecks")]
    public int? FailedChecks { get; init; }

    /// <summary>
    /// The CIS scan's total checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalChecks")]
    public int? TotalChecks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    public CisTargets? Targets { get; init; }

    /// <summary>
    /// The account or organization that schedules the CIS scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledBy")]
    public string? ScheduledBy { get; init; }

    /// <summary>
    /// The security level for the CIS scan. Security level refers to the Benchmark levels that CIS assigns to a profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityLevel")]
    public SecurityLevel? SecurityLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
