using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CvssScoreDetails
{
    /// <summary>
    /// The source for the CVSS score.
    /// </summary>
    [JsonPropertyName("scoreSource")]
    public required string ScoreSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of the CVSS data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cvssSource")]
    public string? CvssSource { get; init; }

    /// <summary>
    /// The CVSS version used in scoring.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CVSS score.
    /// </summary>
    [JsonPropertyName("score")]
    public required double Score { get; init; }

    /// <summary>
    /// The vector for the CVSS score.
    /// </summary>
    [JsonPropertyName("scoringVector")]
    public required string ScoringVector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An object that contains details about adjustment Amazon Inspector made to the CVSS score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adjustments")]
    public IReadOnlyList<CvssScoreAdjustment>? Adjustments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CvssScoreDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScoreSource.ValueEquals(other.ScoreSource)
            && CvssSource.ValueEquals(other.CvssSource)
            && Version.ValueEquals(other.Version)
            && Score.ValueEquals(other.Score)
            && ScoringVector.ValueEquals(other.ScoringVector)
            && Adjustments.ValueEquals(other.Adjustments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScoreSource);
        hash.AddValue(CvssSource);
        hash.AddValue(Version);
        hash.AddValue(Score);
        hash.AddValue(ScoringVector);
        hash.AddValue(Adjustments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
