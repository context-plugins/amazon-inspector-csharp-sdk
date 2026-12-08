using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The reason for the validation failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonUnknownoperation>))]
public sealed class ReasonUnknownoperation : OpenStringEnum<ReasonUnknownoperation>
{
    private ReasonUnknownoperation(string value) : base(value)
    {
    }

    public static readonly ReasonUnknownoperation UnknownOperation = new("UNKNOWN_OPERATION");

    public static readonly ReasonUnknownoperation CannotParse = new("CANNOT_PARSE");

    public static readonly ReasonUnknownoperation FieldValidationFailed = new("FIELD_VALIDATION_FAILED");

    public static readonly ReasonUnknownoperation UnsupportedSbomType = new("UNSUPPORTED_SBOM_TYPE");

    public static readonly ReasonUnknownoperation Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onUnknownOperation,
        Func<TResult> onCannotParse,
        Func<TResult> onFieldValidationFailed,
        Func<TResult> onUnsupportedSbomType,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownOperation => onUnknownOperation(),
            _ when this == CannotParse => onCannotParse(),
            _ when this == FieldValidationFailed => onFieldValidationFailed(),
            _ when this == UnsupportedSbomType => onUnsupportedSbomType(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownOperation,
        Action onCannotParse,
        Action onFieldValidationFailed,
        Action onUnsupportedSbomType,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == UnknownOperation) onUnknownOperation();
        else if (this == CannotParse) onCannotParse();
        else if (this == FieldValidationFailed) onFieldValidationFailed();
        else if (this == UnsupportedSbomType) onUnsupportedSbomType();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
