using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CvssScore
{
    /// <summary>
    /// The base CVSS score used for the finding.
    /// </summary>
    [JsonPropertyName("baseScore")]
    public required double BaseScore { get; init; }

    /// <summary>
    /// The vector string of the CVSS score.
    /// </summary>
    [JsonPropertyName("scoringVector")]
    public required string ScoringVector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of CVSS used for the score.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of the CVSS score.
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
