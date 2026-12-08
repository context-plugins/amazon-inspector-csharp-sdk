using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContinuousIntegrationScanSupportedEvent>))]
public sealed class ContinuousIntegrationScanSupportedEvent : OpenStringEnum<ContinuousIntegrationScanSupportedEvent>
{
    private ContinuousIntegrationScanSupportedEvent(string value) : base(value)
    {
    }

    public static readonly ContinuousIntegrationScanSupportedEvent PullRequest = new("PULL_REQUEST");

    public static readonly ContinuousIntegrationScanSupportedEvent Push = new("PUSH");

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
