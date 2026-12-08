using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AssessmentTarget
{
    /// <summary>
    /// The ARN that specifies the Amazon Inspector assessment target.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon Inspector assessment target.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN that specifies the resource group that is associated with the assessment target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceGroupArn")]
    public string? ResourceGroupArn { get; init; }

    /// <summary>
    /// The time at which the assessment target is created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time at which UpdateAssessmentTarget is called.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
