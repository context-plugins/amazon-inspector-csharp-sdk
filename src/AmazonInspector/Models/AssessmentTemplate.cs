using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AssessmentTemplate
{
    /// <summary>
    /// The ARN of the assessment template.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the assessment template.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the assessment target that corresponds to this assessment template.
    /// </summary>
    [JsonPropertyName("assessmentTargetArn")]
    public required string AssessmentTargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration in seconds specified for this assessment template. The default value is 3600 seconds (one hour). The maximum value is 86400 seconds (one day).
    /// </summary>
    [JsonPropertyName("durationInSeconds")]
    public required int DurationInSeconds { get; init; }

    /// <summary>
    /// The rules packages that are specified for this assessment template.
    /// </summary>
    [JsonPropertyName("rulesPackageArns")]
    public required IReadOnlyList<string> RulesPackageArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-defined attributes that are assigned to every generated finding from the assessment run that uses this assessment template.
    /// </summary>
    [JsonPropertyName("userAttributesForFindings")]
    public required IReadOnlyList<AttributeModel> UserAttributesForFindings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the most recent assessment run associated with this assessment template. This value exists only when the value of assessmentRunCount is greaterpa than zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAssessmentRunArn")]
    public string? LastAssessmentRunArn { get; init; }

    /// <summary>
    /// The number of existing assessment runs associated with this assessment template. This value can be zero or a positive integer.
    /// </summary>
    [JsonPropertyName("assessmentRunCount")]
    public required int AssessmentRunCount { get; init; }

    /// <summary>
    /// The time at which the assessment template is created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && AssessmentTargetArn.ValueEquals(other.AssessmentTargetArn)
            && DurationInSeconds.ValueEquals(other.DurationInSeconds)
            && RulesPackageArns.ValueEquals(other.RulesPackageArns)
            && UserAttributesForFindings.ValueEquals(other.UserAttributesForFindings)
            && LastAssessmentRunArn.ValueEquals(other.LastAssessmentRunArn)
            && AssessmentRunCount.ValueEquals(other.AssessmentRunCount)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(AssessmentTargetArn);
        hash.AddValue(DurationInSeconds);
        hash.AddValue(RulesPackageArns);
        hash.AddValue(UserAttributesForFindings);
        hash.AddValue(LastAssessmentRunArn);
        hash.AddValue(AssessmentRunCount);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
