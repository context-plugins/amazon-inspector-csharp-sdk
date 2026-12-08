using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// An input option that can be set to either START_EVALUATION or SKIP_EVALUATION. START_EVALUATION (the default value), stops the AWS agent from collecting data and begins the results evaluation and the findings generation process. SKIP_EVALUATION cancels the assessment run immediately, after which no findings are generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StopAction>))]
public sealed class StopAction : OpenStringEnum<StopAction>
{
    private StopAction(string value) : base(value)
    {
    }

    public static readonly StopAction StartEvaluation = new("START_EVALUATION");

    public static readonly StopAction SkipEvaluation = new("SKIP_EVALUATION");

    public TResult Match<TResult>(Func<TResult> onStartEvaluation,
        Func<TResult> onSkipEvaluation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StartEvaluation => onStartEvaluation(),
            _ when this == SkipEvaluation => onSkipEvaluation(),
            _ => otherwise(Value)
        };

    public void Match(Action onStartEvaluation, Action onSkipEvaluation, Action<string> otherwise)
    {
        if (this == StartEvaluation) onStartEvaluation();
        else if (this == SkipEvaluation) onSkipEvaluation();
        else otherwise(Value);
    }
}
