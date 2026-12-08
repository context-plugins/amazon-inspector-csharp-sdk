using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The repository event that triggers continuous integration scans for the project.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportedEventInspector2CoverageApi>))]
public sealed class SupportedEventInspector2CoverageApi : OpenStringEnum<SupportedEventInspector2CoverageApi>
{
    private SupportedEventInspector2CoverageApi(string value) : base(value)
    {
    }

    public static readonly SupportedEventInspector2CoverageApi PullRequest = new("PULL_REQUEST");

    public static readonly SupportedEventInspector2CoverageApi Push = new("PUSH");

    public TResult Match<TResult>(Func<TResult> onPullRequest, Func<TResult> onPush, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PullRequest => onPullRequest(),
            _ when this == Push => onPush(),
            _ => otherwise(Value)
        };

    public void Match(Action onPullRequest, Action onPush, Action<string> otherwise)
    {
        if (this == PullRequest) onPullRequest();
        else if (this == Push) onPush();
        else otherwise(Value);
    }
}
