using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScanConfiguration
{
    /// <summary>
    /// The CIS scan configuration's scan configuration ARN.
    /// </summary>
    [JsonPropertyName("scanConfigurationArn")]
    public required string ScanConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIS scan configuration's owner ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The name of the CIS scan configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanName")]
    public string? ScanName { get; init; }

    /// <summary>
    /// The CIS scan configuration's security level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityLevel")]
    public SecurityLevelCisScanConfiguration? SecurityLevel { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public Schedule? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targets")]
    public CisTargets? Targets { get; init; }

    /// <summary>
    /// The CIS scan configuration's tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanConfigurationArn.ValueEquals(other.ScanConfigurationArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && ScanName.ValueEquals(other.ScanName)
            && SecurityLevel.ValueEquals(other.SecurityLevel)
            && Schedule.ValueEquals(other.Schedule)
            && Targets.ValueEquals(other.Targets)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanConfigurationArn);
        hash.AddValue(OwnerId);
        hash.AddValue(ScanName);
        hash.AddValue(SecurityLevel);
        hash.AddValue(Schedule);
        hash.AddValue(Targets);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
