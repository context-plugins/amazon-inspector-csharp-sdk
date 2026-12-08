using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Code that indicates the type of error that is generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeRoledoesnotexistorinvalidtrustrelationship>))]
public sealed class ErrorCodeRoledoesnotexistorinvalidtrustrelationship : OpenStringEnum<ErrorCodeRoledoesnotexistorinvalidtrustrelationship>
{
    private ErrorCodeRoledoesnotexistorinvalidtrustrelationship(string value) : base(value)
    {
    }

    public static readonly ErrorCodeRoledoesnotexistorinvalidtrustrelationship RoleDoesNotExistOrInvalidTrustRelationship = new(
        "ROLE_DOES_NOT_EXIST_OR_INVALID_TRUST_RELATIONSHIP");

    public static readonly ErrorCodeRoledoesnotexistorinvalidtrustrelationship RoleDoesNotHaveCorrectPolicy = new(
        "ROLE_DOES_NOT_HAVE_CORRECT_POLICY");

    public TResult Match<TResult>(Func<TResult> onRoleDoesNotExistOrInvalidTrustRelationship,
        Func<TResult> onRoleDoesNotHaveCorrectPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RoleDoesNotExistOrInvalidTrustRelationship => onRoleDoesNotExistOrInvalidTrustRelationship(),
            _ when this == RoleDoesNotHaveCorrectPolicy => onRoleDoesNotHaveCorrectPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoleDoesNotExistOrInvalidTrustRelationship,
        Action onRoleDoesNotHaveCorrectPolicy,
        Action<string> otherwise)
    {
        if (this == RoleDoesNotExistOrInvalidTrustRelationship) onRoleDoesNotExistOrInvalidTrustRelationship();
        else if (this == RoleDoesNotHaveCorrectPolicy) onRoleDoesNotHaveCorrectPolicy();
        else otherwise(Value);
    }
}
