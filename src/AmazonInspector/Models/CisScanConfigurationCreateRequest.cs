using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScanConfigurationCreateRequest
{
    /// <summary>
    /// The scan name for the CIS scan configuration.
    /// </summary>
    [JsonPropertyName("scanName")]
    public required string ScanName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The security level for the CIS scan configuration. Security level refers to the Benchmark levels that CIS assigns to a profile.
    /// </summary>
    [JsonPropertyName("securityLevel")]
    public required SecurityLevelVariantLenxao SecurityLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required Schedule Schedule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("targets")]
    public required CreateCisTargets Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags for the CIS scan configuration.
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

    public virtual bool Equals(CisScanConfigurationCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanName.ValueEquals(other.ScanName)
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
        hash.AddValue(ScanName);
        hash.AddValue(SecurityLevel);
        hash.AddValue(Schedule);
        hash.AddValue(Targets);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
