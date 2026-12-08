using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AssessmentRun
{
    /// <summary>
    /// The ARN of the assessment run.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The auto-generated name for the assessment run.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the assessment template that is associated with the assessment run.
    /// </summary>
    [JsonPropertyName("assessmentTemplateArn")]
    public required string AssessmentTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the assessment run.
    /// </summary>
    [JsonPropertyName("state")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration of the assessment run.
    /// </summary>
    [JsonPropertyName("durationInSeconds")]
    public required int DurationInSeconds { get; init; }

    /// <summary>
    /// The rules packages selected for the assessment run.
    /// </summary>
    [JsonPropertyName("rulesPackageArns")]
    public required IReadOnlyList<string> RulesPackageArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-defined attributes that are assigned to every generated finding.
    /// </summary>
    [JsonPropertyName("userAttributesForFindings")]
    public required IReadOnlyList<AttributeModel> UserAttributesForFindings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when StartAssessmentRun was called.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time when StartAssessmentRun was called.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The assessment run completion time that corresponds to the rules packages evaluation completion time or failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedAt")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// The last time when the assessment run's state changed.
    /// </summary>
    [JsonPropertyName("stateChangedAt")]
    public required DateTimeOffset StateChangedAt { get; init; }

    /// <summary>
    /// A Boolean value (true or false) that specifies whether the process of collecting data from the agents is completed.
    /// </summary>
    [JsonPropertyName("dataCollected")]
    public required bool DataCollected { get; init; }

    /// <summary>
    /// A list of the assessment run state changes.
    /// </summary>
    [JsonPropertyName("stateChanges")]
    public required IReadOnlyList<AssessmentRunStateChange> StateChanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of notifications for the event subscriptions. A notification about a particular generated finding is added to this list only once.
    /// </summary>
    [JsonPropertyName("notifications")]
    public required IReadOnlyList<AssessmentRunNotification> Notifications
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides a total count of generated findings per severity.
    /// </summary>
    [JsonPropertyName("findingCounts")]
    public required IReadOnlyDictionary<string, int> FindingCounts
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && AssessmentTemplateArn.ValueEquals(other.AssessmentTemplateArn)
            && State.ValueEquals(other.State)
            && DurationInSeconds.ValueEquals(other.DurationInSeconds)
            && RulesPackageArns.ValueEquals(other.RulesPackageArns)
            && UserAttributesForFindings.ValueEquals(other.UserAttributesForFindings)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && StateChangedAt.ValueEquals(other.StateChangedAt)
            && DataCollected.ValueEquals(other.DataCollected)
            && StateChanges.ValueEquals(other.StateChanges)
            && Notifications.ValueEquals(other.Notifications)
            && FindingCounts.ValueEquals(other.FindingCounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(AssessmentTemplateArn);
        hash.AddValue(State);
        hash.AddValue(DurationInSeconds);
        hash.AddValue(RulesPackageArns);
        hash.AddValue(UserAttributesForFindings);
        hash.AddValue(CreatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(StateChangedAt);
        hash.AddValue(DataCollected);
        hash.AddValue(StateChanges);
        hash.AddValue(Notifications);
        hash.AddValue(FindingCounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
