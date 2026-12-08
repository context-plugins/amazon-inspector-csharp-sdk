using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record StopCisMessageProgress
{
    /// <summary>
    /// The progress' total checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalChecks")]
    public int? TotalChecks { get; init; }

    /// <summary>
    /// The progress' successful checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulChecks")]
    public int? SuccessfulChecks { get; init; }

    /// <summary>
    /// The progress' failed checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedChecks")]
    public int? FailedChecks { get; init; }

    /// <summary>
    /// The progress' not evaluated checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notEvaluatedChecks")]
    public int? NotEvaluatedChecks { get; init; }

    /// <summary>
    /// The progress' unknown checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownChecks")]
    public int? UnknownChecks { get; init; }

    /// <summary>
    /// The progress' not applicable checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notApplicableChecks")]
    public int? NotApplicableChecks { get; init; }

    /// <summary>
    /// The progress' informational checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("informationalChecks")]
    public int? InformationalChecks { get; init; }

    /// <summary>
    /// The progress' error checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorChecks")]
    public int? ErrorChecks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
