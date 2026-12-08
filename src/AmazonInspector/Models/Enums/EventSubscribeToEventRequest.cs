using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The event for which you want to receive SNS notifications.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventSubscribeToEventRequest>))]
public sealed class EventSubscribeToEventRequest : OpenStringEnum<EventSubscribeToEventRequest>
{
    private EventSubscribeToEventRequest(string value) : base(value)
    {
    }

    public static readonly EventSubscribeToEventRequest AssessmentRunStarted = new("ASSESSMENT_RUN_STARTED");

    public static readonly EventSubscribeToEventRequest AssessmentRunCompleted = new("ASSESSMENT_RUN_COMPLETED");

    public static readonly EventSubscribeToEventRequest AssessmentRunStateChanged = new("ASSESSMENT_RUN_STATE_CHANGED");

    public static readonly EventSubscribeToEventRequest FindingReported = new("FINDING_REPORTED");

    public static readonly EventSubscribeToEventRequest Other = new("OTHER");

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
