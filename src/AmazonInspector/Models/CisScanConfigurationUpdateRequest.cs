using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScanConfigurationUpdateRequest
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

    /// <summary>
    /// The scan name for the CIS scan configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanName")]
    public string? ScanName { get; init; }

    /// <summary>
    /// The security level for the CIS scan configuration. Security level refers to the Benchmark levels that CIS assigns to a profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityLevel")]
    public SecurityLevelVariantLenxao? SecurityLevel { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public Schedule? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    public UpdateCisTargets? Targets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
