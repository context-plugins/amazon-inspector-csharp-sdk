using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The assessment run state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAssessmentRunStateChange>))]
public sealed class StateAssessmentRunStateChange : OpenStringEnum<StateAssessmentRunStateChange>
{
    private StateAssessmentRunStateChange(string value) : base(value)
    {
    }

    public static readonly StateAssessmentRunStateChange Created = new("CREATED");

    public static readonly StateAssessmentRunStateChange StartDataCollectionPending = new(
        "START_DATA_COLLECTION_PENDING");

    public static readonly StateAssessmentRunStateChange StartDataCollectionInProgress = new(
        "START_DATA_COLLECTION_IN_PROGRESS");

    public static readonly StateAssessmentRunStateChange CollectingData = new("COLLECTING_DATA");

    public static readonly StateAssessmentRunStateChange StopDataCollectionPending = new(
        "STOP_DATA_COLLECTION_PENDING");

    public static readonly StateAssessmentRunStateChange DataCollected = new("DATA_COLLECTED");

    public static readonly StateAssessmentRunStateChange StartEvaluatingRulesPending = new(
        "START_EVALUATING_RULES_PENDING");

    public static readonly StateAssessmentRunStateChange EvaluatingRules = new("EVALUATING_RULES");

    public static readonly StateAssessmentRunStateChange Failed = new("FAILED");

    public static readonly StateAssessmentRunStateChange Error = new("ERROR");

    public static readonly StateAssessmentRunStateChange Completed = new("COMPLETED");

    public static readonly StateAssessmentRunStateChange CompletedWithErrors = new("COMPLETED_WITH_ERRORS");

    public static readonly StateAssessmentRunStateChange Canceled = new("CANCELED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onStartDataCollectionPending,
        Func<TResult> onStartDataCollectionInProgress,
        Func<TResult> onCollectingData,
        Func<TResult> onStopDataCollectionPending,
        Func<TResult> onDataCollected,
        Func<TResult> onStartEvaluatingRulesPending,
        Func<TResult> onEvaluatingRules,
        Func<TResult> onFailed,
        Func<TResult> onError,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithErrors,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == StartDataCollectionPending => onStartDataCollectionPending(),
            _ when this == StartDataCollectionInProgress => onStartDataCollectionInProgress(),
            _ when this == CollectingData => onCollectingData(),
            _ when this == StopDataCollectionPending => onStopDataCollectionPending(),
            _ when this == DataCollected => onDataCollected(),
            _ when this == StartEvaluatingRulesPending => onStartEvaluatingRulesPending(),
            _ when this == EvaluatingRules => onEvaluatingRules(),
            _ when this == Failed => onFailed(),
            _ when this == Error => onError(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithErrors => onCompletedWithErrors(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onStartDataCollectionPending,
        Action onStartDataCollectionInProgress,
        Action onCollectingData,
        Action onStopDataCollectionPending,
        Action onDataCollected,
        Action onStartEvaluatingRulesPending,
        Action onEvaluatingRules,
        Action onFailed,
        Action onError,
        Action onCompleted,
        Action onCompletedWithErrors,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == StartDataCollectionPending) onStartDataCollectionPending();
        else if (this == StartDataCollectionInProgress) onStartDataCollectionInProgress();
        else if (this == CollectingData) onCollectingData();
        else if (this == StopDataCollectionPending) onStopDataCollectionPending();
        else if (this == DataCollected) onDataCollected();
        else if (this == StartEvaluatingRulesPending) onStartEvaluatingRulesPending();
        else if (this == EvaluatingRules) onEvaluatingRules();
        else if (this == Failed) onFailed();
        else if (this == Error) onError();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithErrors) onCompletedWithErrors();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
