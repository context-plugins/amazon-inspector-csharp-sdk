using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Code that indicates the type of error that is generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode AccessDeniedToAssessmentTarget = new("ACCESS_DENIED_TO_ASSESSMENT_TARGET");

    public static readonly ErrorCode AccessDeniedToAssessmentTemplate = new("ACCESS_DENIED_TO_ASSESSMENT_TEMPLATE");

    public static readonly ErrorCode AccessDeniedToAssessmentRun = new("ACCESS_DENIED_TO_ASSESSMENT_RUN");

    public static readonly ErrorCode AccessDeniedToFinding = new("ACCESS_DENIED_TO_FINDING");

    public static readonly ErrorCode AccessDeniedToResourceGroup = new("ACCESS_DENIED_TO_RESOURCE_GROUP");

    public static readonly ErrorCode AccessDeniedToRulesPackage = new("ACCESS_DENIED_TO_RULES_PACKAGE");

    public static readonly ErrorCode AccessDeniedToSnsTopic = new("ACCESS_DENIED_TO_SNS_TOPIC");

    public static readonly ErrorCode AccessDeniedToIamRole = new("ACCESS_DENIED_TO_IAM_ROLE");

    public TResult Match<TResult>(Func<TResult> onAccessDeniedToAssessmentTarget,
        Func<TResult> onAccessDeniedToAssessmentTemplate,
        Func<TResult> onAccessDeniedToAssessmentRun,
        Func<TResult> onAccessDeniedToFinding,
        Func<TResult> onAccessDeniedToResourceGroup,
        Func<TResult> onAccessDeniedToRulesPackage,
        Func<TResult> onAccessDeniedToSnsTopic,
        Func<TResult> onAccessDeniedToIamRole,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDeniedToAssessmentTarget => onAccessDeniedToAssessmentTarget(),
            _ when this == AccessDeniedToAssessmentTemplate => onAccessDeniedToAssessmentTemplate(),
            _ when this == AccessDeniedToAssessmentRun => onAccessDeniedToAssessmentRun(),
            _ when this == AccessDeniedToFinding => onAccessDeniedToFinding(),
            _ when this == AccessDeniedToResourceGroup => onAccessDeniedToResourceGroup(),
            _ when this == AccessDeniedToRulesPackage => onAccessDeniedToRulesPackage(),
            _ when this == AccessDeniedToSnsTopic => onAccessDeniedToSnsTopic(),
            _ when this == AccessDeniedToIamRole => onAccessDeniedToIamRole(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDeniedToAssessmentTarget,
        Action onAccessDeniedToAssessmentTemplate,
        Action onAccessDeniedToAssessmentRun,
        Action onAccessDeniedToFinding,
        Action onAccessDeniedToResourceGroup,
        Action onAccessDeniedToRulesPackage,
        Action onAccessDeniedToSnsTopic,
        Action onAccessDeniedToIamRole,
        Action<string> otherwise)
    {
        if (this == AccessDeniedToAssessmentTarget) onAccessDeniedToAssessmentTarget();
        else if (this == AccessDeniedToAssessmentTemplate) onAccessDeniedToAssessmentTemplate();
        else if (this == AccessDeniedToAssessmentRun) onAccessDeniedToAssessmentRun();
        else if (this == AccessDeniedToFinding) onAccessDeniedToFinding();
        else if (this == AccessDeniedToResourceGroup) onAccessDeniedToResourceGroup();
        else if (this == AccessDeniedToRulesPackage) onAccessDeniedToRulesPackage();
        else if (this == AccessDeniedToSnsTopic) onAccessDeniedToSnsTopic();
        else if (this == AccessDeniedToIamRole) onAccessDeniedToIamRole();
        else otherwise(Value);
    }
}
