using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record SeverityCounts
{
    /// <summary>
    /// The total count of findings from all severities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all")]
    public int? All { get; init; }

    /// <summary>
    /// The total count of medium severity findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("medium")]
    public int? Medium { get; init; }

    /// <summary>
    /// The total count of high severity findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("high")]
    public int? High { get; init; }

    /// <summary>
    /// The total count of critical severity findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("critical")]
    public int? Critical { get; init; }

    /// <summary>
    /// The total count of low severity findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low")]
    public int? Low { get; init; }

    /// <summary>
    /// The total count of informational severity findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("informational")]
    public int? Informational { get; init; }

    /// <summary>
    /// The total count of untriaged findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("untriaged")]
    public int? Untriaged { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
