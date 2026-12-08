using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status code of the SNS notification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnsPublishStatusCode>))]
public sealed class SnsPublishStatusCode : OpenStringEnum<SnsPublishStatusCode>
{
    private SnsPublishStatusCode(string value) : base(value)
    {
    }

    public static readonly SnsPublishStatusCode Success = new("SUCCESS");

    public static readonly SnsPublishStatusCode TopicDoesNotExist = new("TOPIC_DOES_NOT_EXIST");

    public static readonly SnsPublishStatusCode AccessDenied = new("ACCESS_DENIED");

    public static readonly SnsPublishStatusCode InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onTopicDoesNotExist,
        Func<TResult> onAccessDenied,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == TopicDoesNotExist => onTopicDoesNotExist(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onTopicDoesNotExist,
        Action onAccessDenied,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == TopicDoesNotExist) onTopicDoesNotExist();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
