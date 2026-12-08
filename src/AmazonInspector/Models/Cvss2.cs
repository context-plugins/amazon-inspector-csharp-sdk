using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Cvss2
{
    /// <summary>
    /// The CVSS v2 base score for the vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseScore")]
    public double? BaseScore { get; init; }

    /// <summary>
    /// The scoring vector associated with the CVSS v2 score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scoringVector")]
    public string? ScoringVector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
