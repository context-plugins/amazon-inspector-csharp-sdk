using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status code of a failed item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureCode>))]
public sealed class FailureCode : OpenStringEnum<FailureCode>
{
    private FailureCode(string value) : base(value)
    {
    }

    public static readonly FailureCode InvalidArn = new("INVALID_ARN");

    public static readonly FailureCode DuplicateArn = new("DUPLICATE_ARN");

    public static readonly FailureCode ItemDoesNotExist = new("ITEM_DOES_NOT_EXIST");

    public static readonly FailureCode AccessDenied = new("ACCESS_DENIED");

    public static readonly FailureCode LimitExceeded = new("LIMIT_EXCEEDED");

    public static readonly FailureCode InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onInvalidArn,
        Func<TResult> onDuplicateArn,
        Func<TResult> onItemDoesNotExist,
        Func<TResult> onAccessDenied,
        Func<TResult> onLimitExceeded,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidArn => onInvalidArn(),
            _ when this == DuplicateArn => onDuplicateArn(),
            _ when this == ItemDoesNotExist => onItemDoesNotExist(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidArn,
        Action onDuplicateArn,
        Action onItemDoesNotExist,
        Action onAccessDenied,
        Action onLimitExceeded,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == InvalidArn) onInvalidArn();
        else if (this == DuplicateArn) onDuplicateArn();
        else if (this == ItemDoesNotExist) onItemDoesNotExist();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == LimitExceeded) onLimitExceeded();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
