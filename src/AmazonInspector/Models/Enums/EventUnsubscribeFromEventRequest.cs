using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The event for which you want to stop receiving SNS notifications.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventUnsubscribeFromEventRequest>))]
public sealed class EventUnsubscribeFromEventRequest : OpenStringEnum<EventUnsubscribeFromEventRequest>
{
    private EventUnsubscribeFromEventRequest(string value) : base(value)
    {
    }

    public static readonly EventUnsubscribeFromEventRequest AssessmentRunStarted = new("ASSESSMENT_RUN_STARTED");

    public static readonly EventUnsubscribeFromEventRequest AssessmentRunCompleted = new("ASSESSMENT_RUN_COMPLETED");

    public static readonly EventUnsubscribeFromEventRequest AssessmentRunStateChanged = new(
        "ASSESSMENT_RUN_STATE_CHANGED");

    public static readonly EventUnsubscribeFromEventRequest FindingReported = new("FINDING_REPORTED");

    public static readonly EventUnsubscribeFromEventRequest Other = new("OTHER");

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
