using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record FindingDetail
{
    /// <summary>
    /// The finding ARN that the vulnerability details are associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingArn")]
    public string? FindingArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cisaData")]
    public CisaData? CisaData { get; init; }

    /// <summary>
    /// The risk score of the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskScore")]
    public int? RiskScore { get; init; }

    /// <summary>
    /// Information on the evidence of the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidences")]
    public IReadOnlyList<Evidence>? Evidences { get; init; }

    /// <summary>
    /// The MITRE adversary tactics, techniques, or procedures (TTPs) associated with the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttps")]
    public IReadOnlyList<string>? Ttps { get; init; }

    /// <summary>
    /// The known malware tools or kits that can exploit the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tools")]
    public IReadOnlyList<string>? Tools { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitObserved")]
    public ExploitObserved? ExploitObserved { get; init; }

    /// <summary>
    /// The reference URLs for the vulnerability data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceUrls")]
    public IReadOnlyList<string>? ReferenceUrls { get; init; }

    /// <summary>
    /// The Common Weakness Enumerations (CWEs) associated with the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cwes")]
    public IReadOnlyList<string>? Cwes { get; init; }

    /// <summary>
    /// The Exploit Prediction Scoring System (EPSS) score of the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epssScore")]
    public double? EpssScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FindingDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArn.ValueEquals(other.FindingArn)
            && CisaData.ValueEquals(other.CisaData)
            && RiskScore.ValueEquals(other.RiskScore)
            && Evidences.ValueEquals(other.Evidences)
            && Ttps.ValueEquals(other.Ttps)
            && Tools.ValueEquals(other.Tools)
            && ExploitObserved.ValueEquals(other.ExploitObserved)
            && ReferenceUrls.ValueEquals(other.ReferenceUrls)
            && Cwes.ValueEquals(other.Cwes)
            && EpssScore.ValueEquals(other.EpssScore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArn);
        hash.AddValue(CisaData);
        hash.AddValue(RiskScore);
        hash.AddValue(Evidences);
        hash.AddValue(Ttps);
        hash.AddValue(Tools);
        hash.AddValue(ExploitObserved);
        hash.AddValue(ReferenceUrls);
        hash.AddValue(Cwes);
        hash.AddValue(EpssScore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
