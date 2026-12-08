using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The event for which a notification is sent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event AssessmentRunStarted = new("ASSESSMENT_RUN_STARTED");

    public static readonly Event AssessmentRunCompleted = new("ASSESSMENT_RUN_COMPLETED");

    public static readonly Event AssessmentRunStateChanged = new("ASSESSMENT_RUN_STATE_CHANGED");

    public static readonly Event FindingReported = new("FINDING_REPORTED");

    public static readonly Event Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onAssessmentRunStarted,
        Func<TResult> onAssessmentRunCompleted,
        Func<TResult> onAssessmentRunStateChanged,
        Func<TResult> onFindingReported,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssessmentRunStarted => onAssessmentRunStarted(),
            _ when this == AssessmentRunCompleted => onAssessmentRunCompleted(),
            _ when this == AssessmentRunStateChanged => onAssessmentRunStateChanged(),
            _ when this == FindingReported => onFindingReported(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssessmentRunStarted,
        Action onAssessmentRunCompleted,
        Action onAssessmentRunStateChanged,
        Action onFindingReported,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == AssessmentRunStarted) onAssessmentRunStarted();
        else if (this == AssessmentRunCompleted) onAssessmentRunCompleted();
        else if (this == AssessmentRunStateChanged) onAssessmentRunStateChanged();
        else if (this == FindingReported) onFindingReported();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
