using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Specifies the status of the request to generate an exclusions preview.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreviewStatus>))]
public sealed class PreviewStatus : OpenStringEnum<PreviewStatus>
{
    private PreviewStatus(string value) : base(value)
    {
    }

    public static readonly PreviewStatus WorkInProgress = new("WORK_IN_PROGRESS");

    public static readonly PreviewStatus Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onWorkInProgress,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WorkInProgress => onWorkInProgress(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkInProgress, Action onCompleted, Action<string> otherwise)
    {
        if (this == WorkInProgress) onWorkInProgress();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
